using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MockDigiLockerAPI.Data;
using MockDigiLockerAPI.Models;

namespace MockDigiLockerAPI.Middleware
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class AuditLogMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceScopeFactory _scopeFactory;

        public AuditLogMiddleware(RequestDelegate next, IServiceScopeFactory scopeFactory)
        {
            _next = next;
            _scopeFactory=scopeFactory;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            int auditId = 0;

            // create scope to use DbContext
            using (var scope = _scopeFactory.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var audit = new AuditLog
                {
                    UserId = 1, // get from token later
                    DocType = httpContext.Request.Path,
                    RequestedBy = "Authentication",
                    Status = "Request Started",
                    CreatedBy = "System",
                    CreatedDate = DateTime.Now,
                    UpdatedBy = "System",
                    UpdatedDate = DateTime.Now
                };

                db.auditLogs.Add(audit);
                await db.SaveChangesAsync();

                auditId = audit.Id;
            }

                await _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class AuditLogMiddlewareExtensions
    {
        public static IApplicationBuilder UseAuditLogMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AuditLogMiddleware>();
        }
    }
}
