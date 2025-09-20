using IncidentReportApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace IncidentReportApi.Controllers;

[ApiController]
[Route("api/incident")]
public class IncidentController : ControllerBase
{
    private readonly IIncidentService _svc;
    public IncidentController(IIncidentService svc) => _svc = svc;

    // GET /api/incident/{irid}
    [HttpGet("{irid:int}")]
    public async Task<IActionResult> Get(int irid)
    {
        try
        {
            var data = await _svc.GetDataByIRIDAsync(irid);
            if (data == null) return NotFound(new { message = "Incident not found." });
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
