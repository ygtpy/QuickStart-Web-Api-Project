using Microsoft.EntityFrameworkCore;
using QuickStart.WebApi.Entity;

namespace QuickStart.WebApi.Context
{
    public class QuickStartContext : DbContext
    {
        // sql baglantı adresimizi tutar
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-U7H8DH8\\SQLEXPRESS; initial catalog=DbQuickStart; integrated security=true; TrustServerCertificate=true");
        }

        public DbSet<Service> Services { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
    }
}
