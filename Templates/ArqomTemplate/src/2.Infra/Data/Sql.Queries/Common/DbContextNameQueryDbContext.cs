using Microsoft.EntityFrameworkCore;
using Arqom.Infra.Data.Sql.Queries;

namespace ArqomTemplate.Infra.Data.Sql.Queries.Common;

public class DbContextNameQueryDbContext : BaseQueryDbContext
{
    public DbContextNameQueryDbContext(DbContextOptions<DbContextNameQueryDbContext> options) : base(options)
    {
    }
}