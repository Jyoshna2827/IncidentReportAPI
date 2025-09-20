using IncidentReportApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace IncidentReportApi.Controllers;

[ApiController]
[Route("api/violation-history")]
public class ViolationHistoryController : ControllerBase
{
    private readonly IIncidentService _svc;
    public ViolationHistoryController(IIncidentService svc) => _svc = svc;

    // GET /api/violation-history/{mEmpId}
    [HttpGet("{mEmpId:int}")]
    public async Task<IActionResult> Get(int mEmpId)
    {
        try
        {
            // ✅ 1️⃣ Check if the employee is authorised
            bool isAuthorised = await _svc.IsAuthorisedAsync(mEmpId);
            if (!isAuthorised)
            {
                // If no record is found for this EmpID,
                // treat as not authorised
                return Forbid("Employee ID is not authorised to initiate the workflow.");
            }

            // ✅ 2️⃣ If authorised, return violation history
            var data = await _svc.GetViolationHistoryAsync(mEmpId);
            // return empty array if none — front-end will hide copy/clear as needed
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
