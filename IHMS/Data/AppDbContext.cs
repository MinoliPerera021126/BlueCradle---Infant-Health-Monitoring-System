using Microsoft.EntityFrameworkCore;
using IHMS.Models; // You'll create this folder next

namespace IHMS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Parent> Parents { get; set; }
        public DbSet<Midwife> Midwives { get; set; }
        public DbSet<Child> Children { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<VaccineDetails> VaccineDetails { get; set; }
        public DbSet<ChildVaccineSchedule> ChildVaccineSchedules { get; set; }
        public DbSet<ChildMedicalHealth> ChildMedicalHealths { get; set; }
    }
}
