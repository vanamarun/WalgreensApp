using Microsoft.EntityFrameworkCore;
using System;

namespace Walgreens.Models
{
    public class PrescriptionContext : DbContext
    {
        public PrescriptionContext(DbContextOptions<PrescriptionContext> options)
            : base(options)
        {
        }

        public DbSet<Prescription> Prescriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Prescription>().HasData(
                new Prescription
                {
                    PrescriptionId = 1,
                    MedicationName = "Atorvastatin",
                    FillStatus = "New",
                    Cost = 19.99,
                    RequestTime = new DateTime(2025, 01, 10, 14, 30, 0)
                },
                new Prescription
                {
                    PrescriptionId = 2,
                    MedicationName = "Lisinopril",
                    FillStatus = "Filled",
                    Cost = 12.49,
                    RequestTime = new DateTime(2025, 02, 18, 9, 15, 0)
                },
                new Prescription
                {
                    PrescriptionId = 3,
                    MedicationName = "Levothyroxine",
                    FillStatus = "Pending",
                    Cost = 8.75,
                    RequestTime = new DateTime(2025, 03, 05, 11, 20, 0)
                }
            );
        }
    }
}
