using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projektijuhtimine.Application.Infrastructure.Files;
namespace Projektijuhtimine.WebAPI.Controllers;
[Authorize]
[Route("api/files")]
[ApiController]
public class FileUploadController : ControllerBase
{ private readonly IFileClient _files; private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase){".pdf",".png",".jpg",".jpeg",".docx",".xlsx",".txt"};
 public FileUploadController(IFileClient files)=>_files=files;
 [HttpPost("upload")] [RequestSizeLimit(10_000_000)] public async Task<IActionResult> Upload(IFormFile file,CancellationToken ct){ if(file is null||file.Length==0)return BadRequest(new{message="Vali fail."}); if(file.Length>10_000_000)return BadRequest(new{message="Fail on liiga suur (max 10 MB)."}); var ext=Path.GetExtension(file.FileName); if(!Allowed.Contains(ext))return BadRequest(new{message="Seda failitüüpi ei lubata."}); await using var stream=file.OpenReadStream(); var path=await _files.SaveAsync(file.FileName,stream,ct); return Ok(new{fileName=Path.GetFileName(file.FileName),filePath=path,size=file.Length}); }
}
