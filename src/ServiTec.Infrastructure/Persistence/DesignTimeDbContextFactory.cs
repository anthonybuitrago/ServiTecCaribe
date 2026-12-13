using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ServiTec.Infrastructure.Persistence;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ServiTecDbContext>
{
    public ServiTecDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ServiTecDbContext>();
        optionsBuilder.UseSqlite("Data Source=servitec_design.db");
        return new ServiTecDbContext(optionsBuilder.Options);
    }
}
