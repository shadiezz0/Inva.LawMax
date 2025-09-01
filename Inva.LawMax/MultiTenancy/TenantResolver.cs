namespace Inva.LawMax.MultiTenancy
{
    public class TenantInfo
    {
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string ConnectionString { get; set; } = string.Empty;
    }

    public interface ITenantResolver
    {
        TenantInfo? GetTenant(HttpContext context);
        string GetCurrentTenantName(HttpContext context);
    }

    public class DomainTenantResolver : ITenantResolver
    {
        private readonly IConfiguration _configuration;
        private readonly List<TenantInfo> _tenants;

        public DomainTenantResolver(IConfiguration configuration)
        {
            _configuration = configuration;
            _tenants = configuration.GetSection("TenantSettings:Tenants").Get<List<TenantInfo>>() ?? new List<TenantInfo>();
        }

        public TenantInfo? GetTenant(HttpContext context)
        {
            // Try to get tenant from header first
            if (context.Request.Headers.TryGetValue("X-Tenant", out var tenantHeader))
            {
                var tenant = _tenants.FirstOrDefault(t => t.Name.Equals(tenantHeader.ToString(), StringComparison.OrdinalIgnoreCase));
                if (tenant != null) return tenant;
            }

            // Try to get tenant from query string
            if (context.Request.Query.TryGetValue("tenant", out var tenantQuery))
            {
                var tenant = _tenants.FirstOrDefault(t => t.Name.Equals(tenantQuery.ToString(), StringComparison.OrdinalIgnoreCase));
                if (tenant != null) return tenant;
            }

            // Try to get tenant from subdomain
            var host = context.Request.Host.Host;
            if (host.Contains('.'))
            {
                var subdomain = host.Split('.')[0];
                var tenant = _tenants.FirstOrDefault(t => t.Name.Equals(subdomain, StringComparison.OrdinalIgnoreCase));
                if (tenant != null) return tenant;
            }

            // Return default tenant
            var defaultTenantName = _configuration["TenantSettings:DefaultTenant"] ?? "tenant1";
            return _tenants.FirstOrDefault(t => t.Name.Equals(defaultTenantName, StringComparison.OrdinalIgnoreCase));
        }

        public string GetCurrentTenantName(HttpContext context)
        {
            var tenant = GetTenant(context);
            return tenant?.Name ?? "tenant1";
        }
    }

    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ITenantResolver tenantResolver)
        {
            var tenant = tenantResolver.GetTenant(context);
            if (tenant != null)
            {
                context.Items["CurrentTenant"] = tenant;
                context.Items["TenantName"] = tenant.Name;
            }

            await _next(context);
        }
    }
}