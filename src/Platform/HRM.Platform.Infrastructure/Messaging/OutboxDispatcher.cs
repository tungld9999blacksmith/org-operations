using System.Diagnostics;
using HRM.Platform.Abstractions.Time;
using HRM.Platform.Infrastructure.Observability;
using HRM.Platform.Persistence.Outbox;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;
using NpgsqlTypes;

namespace HRM.Platform.Infrastructure.Messaging;

/// <summary>
/// Processes the outbox (ADR-026, ADR-027) in the hrm-api process.
/// Claims use <c>FOR UPDATE SKIP LOCKED</c> together with the lease, so multiple instances never process the same row twice.
/// At-least-once: success → SUCCEEDED; failure → PENDING with exponential backoff and jitter; too many attempts → DEAD.
/// </summary>
internal sealed partial class OutboxDispatcher(
    NpgsqlDataSource dataSource,
    IServiceScopeFactory scopeFactory,
    IntegrationEventRegistry registry,
    CorrelationIdAccessor correlation,
    IClock clock,
    IOptions<OutboxOptions> options,
    ILogger<OutboxDispatcher> logger) : BackgroundService
{
    private readonly OutboxOptions _options = options.Value;
    private DateTimeOffset _lastCleanup = DateTimeOffset.MinValue;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            logger.LogInformation("Outbox dispatcher is off (Outbox:Enabled = false).");
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var claimed = await DispatchBatchAsync(stoppingToken);
                await CleanupIfDueAsync(stoppingToken);

                // A full batch means more work remains: scan again immediately, without waiting.
                if (claimed == _options.BatchSize)
                {
                    continue;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                // Temporary infrastructure error (database): log the exception type and retry in the next cycle.
                LogBatchFailed(logger, ex.GetType().Name);
            }

            try
            {
                await Task.Delay(_options.PollInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    /// <summary>Claims a batch, processes it sequentially and returns the number of claimed rows.</summary>
    internal async Task<int> DispatchBatchAsync(CancellationToken cancellationToken)
    {
        var claimed = await ClaimAsync(clock.UtcNow, cancellationToken);

        foreach (var message in claimed)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await DispatchOneAsync(message, cancellationToken);
        }

        return claimed.Count;
    }

    private async Task DispatchOneAsync(ClaimedMessage message, CancellationToken cancellationToken)
    {
        using var restore = correlation.Use(message.CorrelationId);
        using var activity = HrmTelemetry.Source.StartActivity("outbox.dispatch", ActivityKind.Consumer);
        activity?.SetTag("hrm.outbox.event_type", message.EventType);
        activity?.SetTag("hrm.outbox.attempt", message.Attempts);

        try
        {
            if (!registry.TryGet(message.EventType, out var registration))
            {
                throw new UnknownEventTypeException(message.EventType);
            }

            await using var scope = scopeFactory.CreateAsyncScope();
            await registration.InvokeAsync(message.Payload, scope.ServiceProvider, cancellationToken);

            await UpdateAsync(message.Id, OutboxStatus.Succeeded, processedAt: clock.UtcNow, nextAttemptAt: null, errorType: null, cancellationToken);
            HrmTelemetry.OutboxDispatched.Add(1);
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            // Log only the exception type name, not the message: the message may contain personal data (ADR-026, ADR-027).
            var errorType = ex.GetType().Name;
            var dead = ex is UnknownEventTypeException || message.Attempts >= _options.MaxAttempts;

            HrmTelemetry.OutboxFailed.Add(1);
            LogHandlerFailed(logger, message.EventId, message.EventType, message.Attempts, errorType, dead);

            if (dead)
            {
                HrmTelemetry.OutboxDead.Add(1);
                await UpdateAsync(message.Id, OutboxStatus.Dead, processedAt: clock.UtcNow, nextAttemptAt: null, errorType, cancellationToken);
            }
            else
            {
                await UpdateAsync(message.Id, OutboxStatus.Pending, processedAt: null, nextAttemptAt: clock.UtcNow + Backoff(message.Attempts), errorType, cancellationToken);
            }
        }
    }

    /// <summary>base × 2^(n-1), capped by MaxBackoff, plus ±10% jitter to avoid retries all at once.</summary>
    internal TimeSpan Backoff(int attempts)
    {
        var exponent = Math.Clamp(attempts - 1, 0, 30);
        var raw = _options.BaseBackoff.TotalSeconds * Math.Pow(2, exponent);
        var capped = Math.Min(raw, _options.MaxBackoff.TotalSeconds);
        var jitter = 0.9 + Random.Shared.NextDouble() * 0.2;
        return TimeSpan.FromSeconds(capped * jitter);
    }

    private async Task<List<ClaimedMessage>> ClaimAsync(DateTimeOffset now, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE hrm.shared_outbox_message AS m
            SET lease_until = @lease_until, attempts = m.attempts + 1
            FROM (
                SELECT id
                FROM hrm.shared_outbox_message
                WHERE status = 'PENDING'
                  AND next_attempt_at <= @now
                  AND (lease_until IS NULL OR lease_until < @now)
                ORDER BY id
                LIMIT @batch
                FOR UPDATE SKIP LOCKED
            ) AS due
            WHERE m.id = due.id
            RETURNING m.id, m.event_id, m.event_type, m.payload, m.attempts, m.correlation_id;
            """;

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.Add(new NpgsqlParameter("now", NpgsqlDbType.TimestampTz) { Value = now });
        command.Parameters.Add(new NpgsqlParameter("lease_until", NpgsqlDbType.TimestampTz) { Value = now + _options.Lease });
        command.Parameters.Add(new NpgsqlParameter("batch", NpgsqlDbType.Integer) { Value = _options.BatchSize });

        var result = new List<ClaimedMessage>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(new ClaimedMessage(
                Id: reader.GetInt64(0),
                EventId: reader.GetGuid(1),
                EventType: reader.GetString(2),
                Payload: reader.GetString(3),
                Attempts: reader.GetInt32(4),
                CorrelationId: reader.IsDBNull(5) ? null : reader.GetString(5)));
        }

        return result;
    }

    /// <summary>Updates the status of one row and releases the lease so it can be claimed again when due.</summary>
    private async Task UpdateAsync(
        long id,
        string status,
        DateTimeOffset? processedAt,
        DateTimeOffset? nextAttemptAt,
        string? errorType,
        CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE hrm.shared_outbox_message
            SET status = @status,
                processed_at = COALESCE(@processed_at, processed_at),
                next_attempt_at = COALESCE(@next_attempt_at, next_attempt_at),
                last_error_type = @error_type,
                lease_until = NULL
            WHERE id = @id;
            """;

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Bigint) { Value = id });
        command.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Varchar) { Value = status });
        command.Parameters.Add(new NpgsqlParameter("processed_at", NpgsqlDbType.TimestampTz) { Value = (object?)processedAt ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("next_attempt_at", NpgsqlDbType.TimestampTz) { Value = (object?)nextAttemptAt ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("error_type", NpgsqlDbType.Varchar) { Value = (object?)errorType ?? DBNull.Value });
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>Deletes SUCCEEDED events that were processed too long ago (ADR-026). DEAD events are kept for investigation.</summary>
    private async Task CleanupIfDueAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        if (now - _lastCleanup < _options.CleanupInterval)
        {
            return;
        }

        const string sql = """
            DELETE FROM hrm.shared_outbox_message
            WHERE status = 'SUCCEEDED' AND processed_at < @cutoff;
            """;

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.Add(new NpgsqlParameter("cutoff", NpgsqlDbType.TimestampTz) { Value = now - _options.SucceededRetention });
        await command.ExecuteNonQueryAsync(cancellationToken);
        _lastCleanup = now;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Outbox: batch processing failed, retrying in ({ErrorType})")]
    private static partial void LogBatchFailed(ILogger logger, string errorType);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Outbox: event {EventId} ({EventType}) times {Attempt} failed {ErrorType}; DEAD={Dead}")]
    private static partial void LogHandlerFailed(ILogger logger, Guid eventId, string eventType, int attempt, string errorType, bool dead);

    private sealed record ClaimedMessage(
        long Id,
        Guid EventId,
        string EventType,
        string Payload,
        int Attempts,
        string? CorrelationId);

    private sealed class UnknownEventTypeException(string eventType)
        : Exception($"No handler for event_type {eventType}");
}
