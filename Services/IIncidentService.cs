using IncidentReportApi.Models;

namespace IncidentReportApi.Services;

public interface IIncidentService
{ Task<bool> IsAuthorisedAsync(int mEmpId);
    Task<IEnumerable<Category>> GetCategoriesAsync();
    Task<IEnumerable<ViolationHistory>> GetViolationHistoryAsync(int mEmpId);
    Task<IncidentData?> GetDataByIRIDAsync(int irid);
    Task<int> MasterInsertUpdateAsync(MasterInsertUpdateRequest request);
}
