using Microsoft.AspNetCore.Mvc;
using Inva.LawMax.MultiTenancy;

namespace Inva.LawMax.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TenantsController : ControllerBase
    {
        private readonly ITenantResolver _tenantResolver;
        private readonly IConfiguration _configuration;

        public TenantsController(ITenantResolver tenantResolver, IConfiguration configuration)
        {
            _tenantResolver = tenantResolver;
            _configuration = configuration;
        }

        // GET: api/Tenants
        [HttpGet]
        public ActionResult<IEnumerable<object>> GetTenants()
        {
            var tenants = _configuration.GetSection("TenantSettings:Tenants").Get<List<TenantInfo>>() ?? new List<TenantInfo>();
            
            var result = tenants.Select(t => new
            {
                t.Name,
                t.DisplayName,
                IsDefault = t.Name == _configuration["TenantSettings:DefaultTenant"]
            });

            return Ok(result);
        }

        // GET: api/Tenants/current
        [HttpGet("current")]
        public ActionResult<object> GetCurrentTenant()
        {
            var currentTenant = _tenantResolver.GetTenant(HttpContext);
            
            if (currentTenant == null)
            {
                return Ok(new { Name = "default", DisplayName = "Default Tenant" });
            }

            return Ok(new
            {
                currentTenant.Name,
                currentTenant.DisplayName,
                IsConnected = !string.IsNullOrEmpty(currentTenant.ConnectionString)
            });
        }

        // POST: api/Tenants/switch/{tenantName}
        [HttpPost("switch/{tenantName}")]
        public ActionResult<object> SwitchTenant(string tenantName)
        {
            var tenants = _configuration.GetSection("TenantSettings:Tenants").Get<List<TenantInfo>>() ?? new List<TenantInfo>();
            var tenant = tenants.FirstOrDefault(t => t.Name.Equals(tenantName, StringComparison.OrdinalIgnoreCase));

            if (tenant == null)
            {
                return BadRequest($"Tenant '{tenantName}' not found.");
            }

            // In a real application, you might set a cookie or update user session
            // For now, we'll return the tenant information for the client to handle
            return Ok(new
            {
                Message = $"Switched to tenant: {tenant.DisplayName}",
                Tenant = new
                {
                    tenant.Name,
                    tenant.DisplayName
                },
                Instructions = "Include 'X-Tenant' header in subsequent requests or use '?tenant=' query parameter"
            });
        }
    }
}