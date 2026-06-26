using Bixer.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Bixer.Api
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<SavedJob> SavedJobs { get; set; }
    }
}
