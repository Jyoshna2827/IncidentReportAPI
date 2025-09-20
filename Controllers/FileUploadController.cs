using IncidentReportApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace IncidentReportApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttachmentsController : ControllerBase
{
    [HttpPost("upload")]
    [RequestSizeLimit(10_000_000)] // 10 MB
    public async Task<ActionResult<ApiResponse<FileUploadResponse>>> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(ApiResponse<FileUploadResponse>.Fail("File is required."));
        if (file.Length > 10 * 1024 * 1024)
            return BadRequest(ApiResponse<FileUploadResponse>.Fail("File size can not be more than 10 MB."));

        var folder = Path.Combine(Path.GetTempPath(), "incident-uploads");
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, Path.GetRandomFileName() + Path.GetExtension(file.FileName));
        using (var stream = new FileStream(path, FileMode.Create))
            await file.CopyToAsync(stream);

        return Ok(ApiResponse<FileUploadResponse>.Ok(
            new FileUploadResponse { FileName = file.FileName, FilePath = path },
            "File uploaded successfully"));
    }
}
