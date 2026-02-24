using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ArqomTemplate.Infra.Data.Sql.Commands.Common;

public class DbContextNameCommandDbContextFactory : IDesignTimeDbContextFactory<DbContextNameCommandDbContext>
{
    public DbContextNameCommandDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<DbContextNameCommandDbContext>();

        builder.UseSqlServer("Server =.; Database=DbContextNameDb;User Id =sa ;Password =123 ; MultipleActiveResultSets = true; Encrypt = false");

        return new DbContextNameCommandDbContext(builder.Options);
    }
}