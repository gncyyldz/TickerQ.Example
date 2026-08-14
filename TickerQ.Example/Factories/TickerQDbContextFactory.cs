using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TickerQ.EntityFrameworkCore.DbContextFactory;

namespace TickerQ.Example.Factories
{
    public class TickerQDbContextFactory : IDesignTimeDbContextFactory<TickerQDbContext>
    {
        public TickerQDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<TickerQDbContext>();

            optionsBuilder.UseSqlServer("Server=localhost,1433;Database=TickerQDatabase;User Id=sa;Password=\"1q2w3e4r!'\";TrustServerCertificate=True;",
                options => options.MigrationsAssembly(typeof(Program).Assembly.GetName().Name));

            return new TickerQDbContext(optionsBuilder.Options);
        }
    }
}
