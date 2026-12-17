using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Projektijuhtimine.WebAPI.Controllers;
[Authorize]
public abstract class AdminApiControllerBase : ApiControllerBase { }
