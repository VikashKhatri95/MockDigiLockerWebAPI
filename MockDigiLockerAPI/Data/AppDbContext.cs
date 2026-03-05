using Microsoft.EntityFrameworkCore;
using MockDigiLockerAPI.Models;

namespace MockDigiLockerAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Users> users { get; set; }
        public DbSet<Document> documents { get; set; }
        public DbSet<ApiClient> apiClients { get; set; }
        public DbSet<AuditLog> auditLogs { get; set; }
    }
}
