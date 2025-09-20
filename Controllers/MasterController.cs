using IncidentReportApi.Models;
using IncidentReportApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace IncidentReportApi.Controllers;

[ApiController]
[Route("api/master")]
public class MasterController : ControllerBase
{
    private readonly IIncidentService _svc;
    public MasterController(IIncidentService svc) => _svc = svc;

    // POST /api/master/insert-update
    [HttpPost("insert-update")]
    public async Task<IActionResult> InsertUpdate([FromBody] MasterInsertUpdateRequest request)
    {
        // Basic validation that mirrors UI checks from your screenshots:
        if (request.EmpMEmpID <= 0)
            return BadRequest(new { message = "Employee Name can not be left blank." });

        if (request.IncidentType <= 0)
            return BadRequest(new { message = "Incident type can not be left blank." });

        if (request.CategoryID <= 0)
            return BadRequest(new { message = "Please select category for incident type." });

        if (request.IncidentSeverity <= 0)
            return BadRequest(new { message = "Incident severity can not be left blank." });

        if (string.IsNullOrWhiteSpace(request.IncidentDescription))
            return BadRequest(new { message = "Incident description can not be left blank." });

        // call the repository
        var newId = await _svc.MasterInsertUpdateAsync(request);

        // Respond with new IRID (if SP returns it). If SP returns rows affected, this is still returned.
        return Ok(new { IRID = newId });
    }
}
