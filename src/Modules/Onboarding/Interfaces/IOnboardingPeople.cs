namespace HRM.Onboarding.Interfaces;

/// <summary>Read access to new hires for other modules. Assets issued during onboarding are held under the process person ID.</summary>
public interface IOnboardingPeople
{
    /// <summary>Process person IDs by work email (lower case). Emails that were never onboarded are left out.</summary>
    Task<ILookup<string, long>> FindIdsByEmailAsync(IReadOnlyCollection<string> emails, CancellationToken cancellationToken);
}
