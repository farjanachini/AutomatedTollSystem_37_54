using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TollSystemWeb.Models;

namespace TollSystemWeb.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        public DbSet<Vehicle> Vehicles { get; set; }
        
       public DbSet<User>Users {  get; set; }
        public DbSet<Transaction>Transactions { get; set; }
        public DbSet<Violation> Violations { get; set; }
    }
}
