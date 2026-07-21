using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

public class VaccineContextFactory : IDesignTimeDbContextFactory<VaccineContext>
{
    public VaccineContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<VaccineContext>();
        optionsBuilder.UseSqlite("Data Source=vaccine.db");

        return new VaccineContext(optionsBuilder.Options);
    }
}

