# Backend tests: xUnit, integration, and architecture

This document replaces the EV Care pytest article. HRM uses **xUnit 2.9.3** with `Microsoft.NET.Test.Sdk` (ADR-017).

## 1. Ba project test

| Project | What it checks | Status |
|---|---|---|
| `Tests/HRM.UnitTests` | Aggregates, deadline rules, handlers with fake ports | 16 tests (Onboarding) |
| `Tests/HRM.IntegrationTests` | Endpoints + real PostgreSQL (Testcontainers) | Only the csproj exists, no tests yet; `Testcontainers.PostgreSql` and `Microsoft.AspNetCore.Mvc.Testing` not added yet |
| `Tests/HRM.ArchitectureTests` | Dependency rules for modules, folders, slices (NetArchTest) | Only the csproj exists; `NetArchTest.Rules` not added yet |

The list of packages not added yet is in [src/README.md](../../../src/README.md) section 7.

Shared configuration in `Directory.Build.props`:

- `net10.0`, `Nullable` and `ImplicitUsings` turns on;
- `InternalsVisibleTo` for the three test projects, so tests can access the types `internal` of the module.

## 2. Run

From `hrm/src`:

```powershell
dotnet test Tests\HRM.UnitTests                             # all unit tests
dotnet test Tests\HRM.UnitTests --filter "FullyQualifiedName~Onboarding"
dotnet test Tests\HRM.UnitTests --filter "FullyQualifiedName~OnboardingProcessTests.Publish"
dotnet test Tests\HRM.UnitTests --logger "console;verbosity=detailed"
```

In Visual Studio 2026: **Test Explorer** (Ctrl+E, T) shows and runs each test; set a breakpoint in a test, then choose **Debug Test**.

Current result: `Passed! - Failed: 0, Passed: 16`.

## 3. Structure of a test file

Domain tests need no container, no DB, and no system clock. Use fixed values:

```csharp
namespace HRM.UnitTests.Onboarding;

public class OnboardingProcessTests
{
    private static readonly WorkSchedule Schedule = WorkSchedule.From(new OnboardingOptions());
    private static readonly DateOnly Today = new(2026, 11, 23);
    private static readonly DateOnly Start = new(2026, 12, 1);
    private static readonly DateTimeOffset Now = new(2026, 11, 23, 2, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Publish_moves_to_running_opens_one_case_per_person_and_sets_due_dates()
    {
        var process = NewDraft();
        process.AddPeople([Person("Nguyễn Hoàng Nam", "nam@example.vn")], 7, Now);
        process.AddStep(Step("Receive laptop"), Schedule, 7, Now);

        var result = process.Publish(Schedule, 7, Now);

        Assert.True(result.IsSuccess);
        Assert.Equal(ProcessStatus.Running, process.Status);
        Assert.Equal(1, process.Cases.Count);
    }
}
```

Rules:

- **Fixed time.** Do not use `DateTime.Now` or `DateTimeOffset.UtcNow` in tests. Pass `now` as a parameter, as `OnboardingProcess` does.
- **Test names describe behavior**: `Method_condition_result` or an English sentence like the existing tests. Names can be long.
- **One business assertion per test.** To check several properties of one result, use several `Assert` for the same behavior.
- **Fictional data**: person names, emails `@example.vn`. See [security-pii.md](security-pii.md).
- **Check `Result`, not exceptions** for business errors. The aggregate returns `Result`; the test checks `IsFailure`, `ErrorCode` and `Errors.Single().Target`.

Test sample by name: `DueDateAndTimeStatusTests` checks `DueDateCalculator` and `TimeStatusCalculator` independently of the aggregate.

## 4. Test handler

A handler receives ports through its constructor. In unit tests, use an in-memory fake for `IProcessRepository`, `IUnitOfWork`, `ICurrentUser`, `IClock`. There is no shared helper yet; when you write the first handler test, put the fake in `Tests/HRM.UnitTests/Fakes/`.

```csharp
var handler = new PublishProcessHandler(repo, uow, new FakeCurrentUser(userId: 7, roles: "ONB_HR"), new FixedClock(Now), Schedule);
var result = await handler.Handle(new PublishProcessCommand(1), default);
Assert.Equal(ErrorCodes.PublishValidationFailed, result.ErrorCode);
```

There are no handler tests in the repo yet.

## 5. Integration tests (none yet)

Goals when writing them:

- `WebApplicationFactory<Program>` (`Program` already `public partial`) runs the API in memory.
- Real PostgreSQL through Testcontainers (image `postgres:18.7`), applying migrations before each test class.
- Simulated headers to act as a user.
- Check: status code, `errorCode`, and the state in the DB after each action.

Before you write them, note: Testcontainers needs Docker Desktop running. Use `Collection` to share the container between test classes and avoid repeated startups.

## 6. Architecture tests (none yet)

Goals from [api.md](api.md) section "Dependency rules":

- `Features` does not depend on `Infrastructure` or `HRM.Platform.Persistence`.
- Other modules depend only on `Interfaces` of this module.
- Types outside `Interfaces` is `internal`.
- A slice does not reference another slice.

Write them with NetArchTest.Rules (add the package), one test per rule.

## 7. When you add tests

- Put the test next to the module: `Tests/HRM.UnitTests/<Module>/`.
- Do not use a mock library when a simple fake is enough. Avoid many nested mock layers that are hard to read.
- Tests run fast (under one second for a unit test). Slow tests belong to `IntegrationTests`.
- Tests must not depend on the run order.

## 8. Common errors

| Symptom | Cause | How to handle |
|---|---|---|
| `CS0122: ... is inaccessible due to its protection level` | The test accesses an internal type without `InternalsVisibleTo` | Check that `Directory.Build.props` includes `HRM.UnitTests` |
| `Assert.Equal` off by one hour | Comparing `DateTimeOffset` values in different time zones | Write the expected value in UTC (`TimeSpan.Zero`) |
| A test passes on one machine and fails on another | Depends on the system clock or time zone | Use `IClock` and fixed times |
| `dotnet test` reports no project found | Run from the wrong folder | Run from `hrm/src` |
