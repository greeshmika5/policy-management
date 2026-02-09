using Microsoft.EntityFrameworkCore;
using capstone.Entities;

namespace capstone.Data
{
    public class CapstoneDbContext : DbContext
    {
        public CapstoneDbContext(DbContextOptions<CapstoneDbContext> options) : base(options)
        {
        }

        public DbSet<Policy> Policies { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<PolicyEnrollment> PolicyEnrollments { get; set; }
    }
}