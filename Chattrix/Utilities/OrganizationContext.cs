using Chattrix.Domain.Common.Helper;

namespace Chattrix.Utilities
{
    public class OrganizationContext : IOrganizationContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public OrganizationContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? GetOrganizationId()
        {
            var orgClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("OrganizationId");
            return orgClaim != null ? int.Parse(orgClaim.Value) : (int?)null;
        }
    }
}
