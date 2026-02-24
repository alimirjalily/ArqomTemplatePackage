using Microsoft.EntityFrameworkCore;
using Arqom.Core.RequestResponse.Queries;
using Arqom.Infra.Data.Sql.Queries;
using ArqomTemplate.Core.Contracts.FolderName.Queries;
using ArqomTemplate.Core.RequestResponse.FolderName.Queries.GetById;
using ArqomTemplate.Core.RequestResponse.FolderName.Queries.GetPagedFilter;
using ArqomTemplate.Core.RequestResponse.FolderName.Queries.GetSelectList;
using ArqomTemplate.Infra.Data.Sql.Queries.Common;
using ArqomTemplate.Infra.Data.Sql.Queries.FolderName.Entities;

namespace ArqomTemplate.Infra.Data.Sql.Queries.FolderName;

public class AggregateNameQueryRepository : BaseQueryRepository<DbContextNameQueryDbContext>, IAggregateNameQueryRepository
{
    public AggregateNameQueryRepository(DbContextNameQueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<AggregateNameQr?> ExecuteAsync(AggregateNameGetByIdQuery query)
    {
        return await _dbContext.Set<AggregateName>()
            .Where(AggregateName => AggregateName.Id == query.Id)
            .Select(AggregateName => (AggregateNameQr)AggregateName)
            .FirstOrDefaultAsync();
    }

    public async Task<List<AggregateNameSelectItemQr>> ExecuteAsync(AggregateNameGetSelectListQuery query)
    {
        return await _dbContext.Set<AggregateName>().Select(AggregateName => (AggregateNameSelectItemQr)AggregateName).ToListAsync();
    }

    public async Task<PagedData<AggregateNameListItemQr>> ExecuteAsync(AggregateNameGetPagedFilterQuery query)
    {
        var filter = _dbContext.Set<AggregateName>().AsQueryable();

        return await filter.ToPagedData(query, AggregateName => (AggregateNameListItemQr)AggregateName);
    }
}