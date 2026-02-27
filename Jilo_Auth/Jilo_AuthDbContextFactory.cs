using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Jilo_Auth.Infrastructure.Data;

namespace Jilo_Auth
{
    public class Jilo_AuthDbContextFactory : IDesignTimeDbContextFactory<Jilo_AuthDB>
    {
        public Jilo_AuthDB CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<Jilo_AuthDB>();
            
            optionsBuilder.UseNpgsql(
                "Host=localhost;Port=5435;Database=auth;Username=developer;Password=auth",
                npgsqlOptions => 
                {
                    npgsqlOptions.MigrationsHistoryTable("EFMigrationsHistory", "public");
                    npgsqlOptions.MigrationsAssembly(typeof(Jilo_AuthDB).Assembly.FullName);
                }
            );

            return new Jilo_AuthDB(optionsBuilder.Options);
        }
    }
}