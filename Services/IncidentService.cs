using IncidentReportApi.Models;
using IncidentReportApi.Repositories;

namespace IncidentReportApi.Services;

public class IncidentService : IIncidentService
{
    private readonly IIncidentRepository _repo;
    public IncidentService(IIncidentRepository repo) => _repo = repo;
    public Task<bool> IsAuthorisedAsync(int mEmpId) => _repo.IsAuthorisedAsync(mEmpId);

    public Task<IEnumerable<Category>> GetCategoriesAsync() => _repo.GetCategoriesAsync();
    public Task<IEnumerable<ViolationHistory>> GetViolationHistoryAsync(int mEmpId) => _repo.GetViolationHistoryAsync(mEmpId);
    public Task<IncidentData?> GetDataByIRIDAsync(int irid) => _repo.GetDataByIRIDAsync(irid);
    public Task<int> MasterInsertUpdateAsync(MasterInsertUpdateRequest request) => _repo.MasterInsertUpdateAsync(request);
}
