using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
namespace Projektijuhtimine.WebAPI.Controllers;
[AllowAnonymous]
[Route("api/public")]
[ApiController]
public class PublicController : ControllerBase
{
 private readonly ApplicationDbContext _db; public PublicController(ApplicationDbContext db)=>_db=db;
 [HttpGet("projects")] public async Task<IActionResult> Projects(CancellationToken ct) => Ok(await _db.Projects.AsNoTracking().OrderBy(x=>x.Name).Select(x=>new {x.Id,x.Name,x.StartDate,x.Deadline}).ToListAsync(ct));
 [HttpGet("health")] public IActionResult Health()=>Ok(new {status="ok"});
}
