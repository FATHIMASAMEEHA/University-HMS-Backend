using HMSProject.Models;
using Microsoft.EntityFrameworkCore;

namespace HMSProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Defaulter> Defaulters { get; set; }
        public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }

        public DbSet<StudentLogin> StudentLogins { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<ContactInformation> ContactInformations { get; set; }
        public DbSet<Hostel> Hostels { get; set; }

    }
}