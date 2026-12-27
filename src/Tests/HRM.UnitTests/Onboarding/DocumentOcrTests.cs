using HRM.Onboarding.Common.Documents;
using HRM.Onboarding.Domain;
using HRM.Onboarding.Domain.Documents;
using HRM.Onboarding.Domain.Repositories;
using HRM.Onboarding.Interfaces;
using HRM.Platform.Abstractions.Files;
using HRM.Platform.Abstractions.Ocr;
using HRM.Platform.Abstractions.Persistence;
using HRM.Platform.Abstractions.Time;
using HRM.SharedKernel;
using HRM.UnitTests.Common;
using Microsoft.Extensions.Options;

namespace HRM.UnitTests.Onboarding;

/// <summary>The OCR engine is a stub: these tests cover what happens around it.</summary>
public class DocumentOcrTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 23, 2, 0, 0, TimeSpan.Zero);
    private readonly OnboardingDocument _document =
        OnboardingDocument.Upload(5, DocumentCatalog.Find("CCCD")!, "key", "scan.pdf", "application/pdf", true, false, 9, Now);
    private int _saves;

    private static IDocumentOcr Engine(Func<CancellationToken, Task<OcrResult>> read) =>
        TestDoubles.Stub<IDocumentOcr>((nameof(IDocumentOcr.ExtractFieldsAsync), args => read((CancellationToken)args[1]!)));

    private static DocumentReader Reader(Func<CancellationToken, Task<OcrResult>> read) => new(Engine(read), Options.Create(new OnboardingOptions()));

    private static async Task<OcrResult> Never(CancellationToken cancellationToken)
    {
        await Task.Delay(Timeout.Infinite, cancellationToken);
        throw new InvalidOperationException();
    }

    private Task<OcrOutcome> Read(DocumentReader reader, CancellationToken cancellationToken = default) =>
        reader.ReadAsync(_document, Stream.Null, "Nguyễn Hoàng Nam", TimeSpan.FromMilliseconds(50), cancellationToken);

    [Fact]
    public async Task A_result_fills_the_fields()
    {
        var outcome = await Read(Reader(_ => Task.FromResult(new OcrResult("test", [new OcrField("address", "Hà Nội", 0.9m)]))));

        Assert.Equal(OcrOutcome.Done, outcome);
        Assert.Equal("Hà Nội", _document.ValueOf("address"));
    }

    [Fact]
    public async Task A_slow_or_failing_engine_leaves_the_document_waiting()
    {
        Assert.Equal(OcrOutcome.Later, await Read(Reader(Never)));
        Assert.Equal(OcrOutcome.Later, await Read(Reader(_ => throw new HttpRequestException("503"))));
        Assert.True(_document.OcrPending);
    }

    [Fact]
    public async Task Without_an_engine_the_fields_are_typed_by_hand()
    {
        Assert.Equal(OcrOutcome.Unavailable, await Read(Reader(_ => throw new OcrUnavailableException("none"))));
        Assert.False(_document.OcrPending);
    }

    [Fact]
    public async Task A_cancelled_request_is_not_reported_as_a_slow_engine() =>
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Read(Reader(Never), new CancellationToken(true)));

    [Fact]
    public async Task The_background_read_retries_then_gives_up_so_the_submission_is_not_blocked()
    {
        var failing = Reader(_ => throw new HttpRequestException("503"));

        await Assert.ThrowsAsync<TimeoutException>(() => Handle(failing, requestedAt: Now.AddMinutes(-9)));
        Assert.True(_document.OcrPending);
        Assert.Equal(0, _saves);

        await Handle(failing, requestedAt: Now.AddMinutes(-10));
        Assert.False(_document.OcrPending);
        Assert.Equal(1, _saves);
    }

    [Fact]
    public async Task The_background_read_stores_the_values_and_the_flags()
    {
        await Handle(Reader(_ => Task.FromResult(new OcrResult("test", [new OcrField("full_name", "TRAN THU HA", 0.99m)]))), Now);

        Assert.False(_document.OcrPending);
        Assert.Contains(_document.Flags, f => f is { Kind: DocumentFlagKind.Inconsistent, FieldKey: "full_name" });
        Assert.Equal(1, _saves);
    }

    private Task Handle(DocumentReader reader, DateTimeOffset requestedAt)
    {
        var process = RunningProcess.With("Nguyễn Hoàng Nam");
        process.Cases.Single().WithId(5);
        var records = TestDoubles.Stub<ICaseRecordRepository>(
            (nameof(ICaseRecordRepository.FindDocumentByFileAsync), _ => Task.FromResult<OnboardingDocument?>(_document)),
            (nameof(ICaseRecordRepository.ListDocumentsAsync), _ => Task.FromResult<IReadOnlyList<OnboardingDocument>>([_document])));
        var processes = TestDoubles.Stub<IProcessRepository>(
            (nameof(IProcessRepository.FindByCaseAsync), _ => Task.FromResult<OnboardingProcess?>(process)));
        var files = TestDoubles.Stub<IFileStorage>((nameof(IFileStorage.OpenReadAsync), _ => Task.FromResult<Stream>(new MemoryStream())));
        var unitOfWork = TestDoubles.Stub<IUnitOfWork>((nameof(IUnitOfWork.SaveChangesAsync), _ => Task.FromResult(++_saves)));
        var clock = TestDoubles.Stub<IClock>(("get_UtcNow", _ => Now));
        return new DocumentOcrRequestedHandler(records, processes, files, reader, unitOfWork, clock)
            .HandleAsync(new DocumentOcrRequested("key", requestedAt), CancellationToken.None);
    }
}
