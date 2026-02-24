using Arqom.Infra.Data.Sql.Commands;
using ArqomTemplate.Core.Domain.FolderName.Entities;
using ArqomTemplate.Infra.Data.Sql.Commands.Common;
using ArqomTemplate.Core.Domain.FolderName.Repositories;

namespace ArqomTemplate.Infra.Data.Sql.Commands.FolderName;

public sealed class AggregateNameCommandRepository
    : BaseCommandRepository<AggregateName, DbContextNameCommandDbContext, int>, IAggregateNameCommandRepository
{
    public AggregateNameCommandRepository(DbContextNameCommandDbContext dbContext) : base(dbContext)
    {
    }
}