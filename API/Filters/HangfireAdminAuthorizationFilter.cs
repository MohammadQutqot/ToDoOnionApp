
using Hangfire.Dashboard;
using Microsoft.AspNetCore.Hosting;
using core.Constants;

namespace API.Filters
{
    public class HangfireAdminAuthorizationFilter : IDashboardAuthorizationFilter
    {
        private readonly IWebHostEnvironment _environment;

        public HangfireAdminAuthorizationFilter(
            IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public bool Authorize(DashboardContext context)
        {
            if (_environment.IsDevelopment())
            {
                return true;
            }

            var httpContext = context.GetHttpContext();

            return httpContext.User.Identity?.IsAuthenticated == true
                && httpContext.User.IsInRole(Roles.Admin);
        }
    }
}
