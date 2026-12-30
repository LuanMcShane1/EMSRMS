using Microsoft.EntityFrameworkCore;

namespace EMSRMS.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
    }
}
