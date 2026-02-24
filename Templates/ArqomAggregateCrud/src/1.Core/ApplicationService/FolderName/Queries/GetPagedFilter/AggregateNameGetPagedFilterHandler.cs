using Arqom.Core.ApplicationServices.Queries;
using Arqom.Core.RequestResponse.Queries;
using Arqom.Utilities;
using ArqomTemplate.Core.Contracts.FolderName.Queries;
using ArqomTemplate.Core.RequestResponse.FolderName.Queries.GetPagedFilter;

namespace ArqomTemplate.Core.ApplicationService.FolderName.Queries.GetPagedFilter;

public sealed class AggregateNameGetPagedFilterHandler : QueryHandler<AggregateNameGetPagedFilterQuery, PagedData<AggregateNameListItemQr>>
{
    private readonly IAggregateNameQueryRepository _queryRepository;

    public AggregateNameGetPagedFilterHandler(ArqomServices arqomServices, IAggregateNameQueryRepository queryRepository) 
        : base(arqomServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<PagedData<AggregateNameListItemQr>>> Handle(AggregateNameGetPagedFilterQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}