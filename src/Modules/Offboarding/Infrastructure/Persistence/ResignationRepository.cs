using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HRM.Offboarding.Infrastructure.Persistence;

internal sealed class ResignationRepository(HrmDbContext db) : IResignationRepository
{
    private IQueryable<ResignationRequest> Requests => db.Set<ResignationRequest>().Include("_approvals");

    public Task<ResignationRequest?> FindAsync(long id, CancellationToken cancellationToken) =>
        Requests.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<IReadOnlyList<ResignationRequest>> ListAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken) =>
        await Requests.Where(r => ids.Contains(r.Id)).OrderBy(r => r.Id).ToListAsync(cancellationToken);

    public Task<bool> HasOpenAsync(long employeeId, CancellationToken cancellationToken) =>
        db.Set<ResignationRequest>().AnyAsync(r => r.EmployeeId == employeeId
            && (r.Status == ResignationStatus.Submitted || r.Status == ResignationStatus.InApproval || r.Status == ResignationStatus.Approved),
            cancellationToken);

    public void Add(ResignationRequest request) => db.Set<ResignationRequest>().Add(request);
}
