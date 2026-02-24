using Arqom.Extensions.DependencyInjection.Abstractions;
using Arqom.Infra.Data.Sql.Commands;

namespace ArqomTemplate.Infra.Data.Sql.Commands.Common;

public class DbContextNameEfUnitOfWork : BaseEntityFrameworkUnitOfWork<DbContextNameCommandDbContext>, IScopeLifetime
{
    public DbContextNameEfUnitOfWork(DbContextNameCommandDbContext dbContext) : base(dbContext)
    {
    }
}
