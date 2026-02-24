using Arqom.Core.ApplicationServices.Queries;
using Arqom.Core.RequestResponse.Queries;
using Arqom.Utilities;
using ArqomTemplate.Core.Contracts.FolderName.Queries;
using ArqomTemplate.Core.RequestResponse.FolderName.Queries.GetById;

namespace ArqomTemplate.Core.ApplicationService.FolderName.Queries.GetById;

public sealed class AggregateNameGetByIdHandler : QueryHandler<AggregateNameGetByIdQuery, AggregateNameQr?>
{
    private readonly IAggregateNameQueryRepository _queryRepository;

    public AggregateNameGetByIdHandler(ArqomServices arqomServices, IAggregateNameQueryRepository queryRepository) 
        : base(arqomServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<AggregateNameQr?>> Handle(AggregateNameGetByIdQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}