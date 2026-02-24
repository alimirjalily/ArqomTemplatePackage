using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Arqom.Extensions.Events.Outbox.Dal.EF;

namespace ArqomTemplate.Infra.Data.Sql.Commands.Common;

public class DbContextNameCommandDbContext : BaseOutboxCommandDbContext
{
    public DbContextNameCommandDbContext(DbContextOptions<DbContextNameCommandDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(builder);
    }
}