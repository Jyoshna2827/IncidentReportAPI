using IncidentReportApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace IncidentReportApi.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly IIncidentService _svc;
    public CategoriesController(IIncidentService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var data = await _svc.GetCategoriesAsync();
            return Ok(data); // no parameters for this SP
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
