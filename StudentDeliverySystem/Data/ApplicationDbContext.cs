using Microsoft.EntityFrameworkCore;
using StudentDeliverySystem.Models;
//using StudentDeliverySystem.Models;
namespace StudentDeliverySystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>
        options) : base(options)
        { }
        public DbSet<User> Users { get; set; }
        public DbSet<DeliveryRequest> DeliveryRequests { get; set; }
    }
}