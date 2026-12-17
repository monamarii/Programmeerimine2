using System;
using System.Linq;
using System.Security.Claims;
using Projektijuhtimine.Application.Authentication;
using Microsoft.AspNetCore.Http;

namespace Projektijuhtimine.WebAPI
{
    public class WebUserProvider : IUserProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public WebUserProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? GetUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.Claims?
                .Where(claim => claim.Type == ClaimTypes.NameIdentifier)
                .FirstOrDefault();
            
            if(userIdClaim == null)
            {
                return null;
            }

            return int.Parse(userIdClaim.Value);
        }
    }
}
