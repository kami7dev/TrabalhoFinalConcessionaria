using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;


namespace Concessionaria.Infrastructure.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ConcessionariaDbContext>
    {
        public ConcessionariaDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<ConcessionariaDbContext>();
            builder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=ConcessionariaDb;Trusted_Connection=True;");
            return new ConcessionariaDbContext(builder.Options);
        }
    }
}