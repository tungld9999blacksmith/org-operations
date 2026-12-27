using HRM.Organization.Domain;
using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HRM.Organization.Infrastructure;

/// <summary>
/// Fictional departments and employees for local development (<c>Organization:SeedDemoData = true</c>). Runs only when the table is
/// empty. Real data comes from the HR system synchronization, which does not exist yet.
/// </summary>
internal sealed class DemoOrganizationSeeder(IServiceScopeFactory scopes, IConfiguration configuration, IHostEnvironment environment) : IHostedService
{
    public const string EnabledKey = "Organization:SeedDemoData";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!configuration.GetValue<bool>(EnabledKey))
        {
            return;
        }

        if (!environment.IsDevelopment())
        {
            throw new InvalidOperationException($"{EnabledKey} can be enabled in Development only.");
        }

        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<HrmDbContext>();
        if (await db.Set<Department>().AnyAsync(cancellationToken))
        {
            return;
        }

        db.AddRange(
            new Department(10, "HR", "Human Resources"),
            new Department(20, "IT", "IT"),
            new Department(21, "ADM", "Administration"),
            new Department(22, "SEC", "Security"),
            new Department(23, "CNB", "C&B"),
            new Department(24, DepartmentCodesInternal.Lnd, "L&D"),
            new Department(31, "TECH", "Technology Division"));

        db.AddRange(
            new Employee(1, "Vũ Thị Mẫu", "hr@example.com", "HR Onboarding", 10, isLead: true),
            new Employee(2, "Trần Thị Mẫu", "hradmin@example.com", "HR Admin", 10, isLead: false),
            new Employee(200, "Phạm Văn Mẫu", "it.lead@example.com", "Head of IT", 20, isLead: true),
            new Employee(201, "Đinh Văn Mẫu", "it.staff@example.com", "IT Technician", 20, isLead: false),
            new Employee(210, "Nguyễn Thị Mẫu", "adm.lead@example.com", "Head of Administration", 21, isLead: true),
            new Employee(230, "Hoàng Thị Mẫu", "cnb.lead@example.com", "C&B Lead", 23, isLead: true),
            new Employee(240, "Lê Văn Mẫu", "lnd.lead@example.com", "L&D Lead", 24, isLead: true),
            new Employee(310, "Đỗ Văn Mẫu", "tech.manager@example.com", "Engineering Manager", 31, isLead: true),
            new Employee(311, "Bùi Thị Mẫu", "tech.buddy@example.com", "Software Engineer", 31, isLead: false));

        await db.SaveChangesAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

internal static class DepartmentCodesInternal
{
    public const string Lnd = Interfaces.DepartmentCodes.LearningAndDevelopment;
}
