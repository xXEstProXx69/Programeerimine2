using KooliProjekt.Application.Infrastructure;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace KooliProjekt.WebAPI
{
    public class WebUserProvider : IUserProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public WebUserProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? UserId()
        {
            var claim = _httpContextAccessor.HttpContext?.User
                .FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null || !int.TryParse(claim.Value, out var userId))
            {
                return null;
            }

            return userId;
        }
    }
}