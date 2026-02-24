using Arqom.Core.RequestResponse.Queries;
using ArqomTemplate.Core.RequestResponse.FolderName.Queries.GetById;
using ArqomTemplate.Core.RequestResponse.FolderName.Queries.GetPagedFilter;
using ArqomTemplate.Core.RequestResponse.FolderName.Queries.GetSelectList;

namespace ArqomTemplate.Core.Contracts.FolderName.Queries;

public interface IAggregateNameQueryRepository
{
    Task<AggregateNameQr?> ExecuteAsync(AggregateNameGetByIdQuery query);

    Task<List<AggregateNameSelectItemQr>> ExecuteAsync(AggregateNameGetSelectListQuery query);

    Task<PagedData<AggregateNameListItemQr>> ExecuteAsync(AggregateNameGetPagedFilterQuery query);
}