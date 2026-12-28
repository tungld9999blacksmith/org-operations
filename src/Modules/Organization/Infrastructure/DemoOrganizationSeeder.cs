using HRM.Organization.Domain;
using HRM.Organization.Interfaces;
using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HRM.Organization.Infrastructure;

/// <summary>
/// Fictional departments and employees for local development (<c>Organization:SeedDemoData = true</c>). Runs only when the table is
/// empty; a database that already holds the demo set gets the rows that were added later. Real data comes from the HR system
/// synchronization, which does not exist yet.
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
        if (!await db.Set<Department>().AnyAsync(cancellationToken))
        {
            AddPeople(db);
            await db.SaveChangesAsync(cancellationToken);
        }

        if (await db.Set<Employee>().AnyAsync(e => e.Id == 1 && e.Email == DemoHrEmail, cancellationToken)
            && !await db.Set<EmploymentRecord>().AnyAsync(cancellationToken))
        {
            await AddOffboardingDataAsync(db, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private const string DemoHrEmail = "hr@example.com";

    private static void AddPeople(HrmDbContext db)
    {
        db.AddRange(
            new Department(10, "HR", "Human Resources"),
            new Department(20, "IT", "IT"),
            new Department(21, "ADM", "Administration"),
            new Department(22, "SEC", "Security"),
            new Department(23, "CNB", "C&B"),
            new Department(24, DepartmentCodesInternal.Lnd, "L&D"),
            new Department(31, "TECH", "Technology Division"));

        db.AddRange(
            new Employee(1, "Vũ Thị Mẫu", DemoHrEmail, "HR Onboarding", 10, isLead: true),
            new Employee(2, "Trần Thị Mẫu", "hradmin@example.com", "HR Admin", 10, isLead: false),
            new Employee(200, "Phạm Văn Mẫu", "it.lead@example.com", "Head of IT", 20, isLead: true),
            new Employee(201, "Đinh Văn Mẫu", "it.staff@example.com", "IT Technician", 20, isLead: false),
            new Employee(210, "Nguyễn Thị Mẫu", "adm.lead@example.com", "Head of Administration", 21, isLead: true),
            new Employee(230, "Hoàng Thị Mẫu", "cnb.lead@example.com", "C&B Lead", 23, isLead: true),
            new Employee(240, "Lê Văn Mẫu", "lnd.lead@example.com", "L&D Lead", 24, isLead: true),
            new Employee(310, "Đỗ Văn Mẫu", "tech.manager@example.com", "Engineering Manager", 31, isLead: true),
            new Employee(311, "Bùi Thị Mẫu", "tech.buddy@example.com", "Software Engineer", 31, isLead: false));
    }

    /// <summary>Accounting, more engineers and the employment data that Offboarding reads.</summary>
    private static async Task AddOffboardingDataAsync(HrmDbContext db, CancellationToken cancellationToken)
    {
        if (!await db.Set<Department>().AnyAsync(d => d.Id == 25 || d.Code == DepartmentCodes.Accounting, cancellationToken))
        {
            db.AddRange(
                new Department(25, DepartmentCodes.Accounting, "Accounting"),
                new Employee(250, "Ngô Thị Mẫu", "fin.lead@example.com", "Head of Accounting", 25, isLead: true),
                new Employee(312, "Trịnh Văn Mẫu", "tech.dev@example.com", "Software Engineer", 31, isLead: false),
                new Employee(313, "Mai Thị Mẫu", "tech.qa@example.com", "QA Engineer", 31, isLead: false));
            await db.SaveChangesAsync(cancellationToken);
        }

        // Closed far ahead so that a demo settlement can be sent at any time.
        var timesheet = new DateOnly(2099, 12, 31);
        var ids = await db.Set<Employee>().Select(e => e.Id).ToListAsync(cancellationToken);
        db.AddRange(new[]
            {
                new EmploymentRecord(1, ContractType.Indefinite, null, 6, 0, 12, timesheet),
                new EmploymentRecord(2, ContractType.Indefinite, 1, 4.5m, 0, 12, timesheet),
                new EmploymentRecord(200, ContractType.Indefinite, null, 8, 0, 12, timesheet),
                new EmploymentRecord(201, ContractType.Fixed12To36, 200, 3, 0, 12, timesheet),
                new EmploymentRecord(310, ContractType.Indefinite, null, 10, 1, 12, timesheet),
                new EmploymentRecord(311, ContractType.Indefinite, 310, 5.5m, 1, 12, timesheet),
                new EmploymentRecord(312, ContractType.Under12Months, 310, 1, 0, 12, timesheet),
                new EmploymentRecord(313, ContractType.Probation, 310, 0, 0, 12, timesheet),
            }
            .Where(e => ids.Contains(e.Id)));
    }
}

internal static class DepartmentCodesInternal
{
    public const string Lnd = DepartmentCodes.LearningAndDevelopment;
}
