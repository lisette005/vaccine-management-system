using Microsoft.EntityFrameworkCore;
using VaccineManagement.Models;

public class VaccineContext : DbContext
{
    public DbSet<Vaccine> Vaccines { get; set; }
    public DbSet<Patient> Patients { get; set; }

    public VaccineContext(DbContextOptions<VaccineContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=app.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vaccine>().HasData(
            new Vaccine
            {
                Id = 1,
                Name = "Pfizer/BioNTech",
                DosesRequired = 2,
                DaysBetweenDoses = 21,
                TotalDosesReceived = 10000,
                TotalDosesLeft = 10000
            },
            new Vaccine
            {
                Id = 2,
                Name = "Johnson & Johnson",
                DosesRequired = 1,
                DaysBetweenDoses = null,
                TotalDosesReceived = 5000,
                TotalDosesLeft = 5000
            },

            new Vaccine
            {
                Id = 3,
                Name = "Moderna",
                DosesRequired = 2,
                DaysBetweenDoses = 28,
                TotalDosesReceived = 8000,
                TotalDosesLeft = 5

            });
        modelBuilder.Entity<Patient>().HasData(
            new Patient
            {
                Id = 1,
                Name = "John Doe",
                VaccineId = 1,
                FirstDose = new DateTime(2021, 2, 18),
                SecondDose = new DateTime(2021, 3, 11)
            },
            new Patient
            {
                Id = 2,
                Name = "Jane Doe",
                VaccineId = 1,
                FirstDose = new DateTime(2021, 2, 18),
                SecondDose = null
            },
            new Patient
            {
                Id = 3,
                Name = "Tom Smith",
                VaccineId = 2,
                FirstDose = new DateTime(2021, 3, 12),
                SecondDose = null
            },
            new Patient
            {
                Id = 4,
                Name = "Jim Lee",
                VaccineId = 3,
                FirstDose = new DateTime(2021, 3, 12),
                SecondDose = null
            }
            );
    }
}


