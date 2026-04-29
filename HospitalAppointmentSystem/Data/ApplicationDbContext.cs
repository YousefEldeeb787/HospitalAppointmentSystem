using Microsoft.EntityFrameworkCore;
using HospitalAppointmentSystem.Models;
using System.Collections.Generic;
using System.Numerics;

namespace HospitalAppointmentSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<Service> Service { get; set; } 


    }
}
