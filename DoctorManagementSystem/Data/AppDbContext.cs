using DoctorManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace DoctorManagementSystem.Data
{
    public class AppDbContext : DbContext
    {



        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Patient> Patients { get; set; }



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=3MOELJO\\SQLEXPRESS;Database=DoctorManagementSystem;Trusted_Connection=True;TrustServerCertificate=True");
        }



    }
    
}