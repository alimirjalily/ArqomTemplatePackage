using Arqom.Core.ApplicationServices.Queries;
using Arqom.Core.RequestResponse.Queries;
using Arqom.Utilities;
using ArqomTemplate.Core.Contracts.FolderName.Queries;
using ArqomTemplate.Core.RequestResponse.FolderName.Queries.GetSelectList;

namespace ArqomTemplate.Core.ApplicationService.FolderName.Queries.GetSelectList;

public sealed class AggregateNameGetSelectListHandler : QueryHandler<AggregateNameGetSelectListQuery, List<AggregateNameSelectItemQr>>
{
    private readonly IAggregateNameQueryRepository _queryRepository;

    public AggregateNameGetSelectListHandler(ArqomServices arqomServices, IAggregateNameQueryRepository queryRepository) 
        : base(arqomServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<AggregateNameSelectItemQr>>> Handle(AggregateNameGetSelectListQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}