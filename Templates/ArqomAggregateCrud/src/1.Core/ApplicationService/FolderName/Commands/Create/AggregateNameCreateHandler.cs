using Arqom.Core.ApplicationServices.Commands;
using Arqom.Core.RequestResponse.Commands;
using Arqom.Utilities;
using ArqomTemplate.Core.Domain.FolderName.Entities;
using ArqomTemplate.Core.Domain.FolderName.Repositories;
using ArqomTemplate.Core.Domain.FolderName.Parameters;
using ArqomTemplate.Core.RequestResponse.FolderName.Commands.Create;

namespace ArqomTemplate.Core.ApplicationService.FolderName.Commands.Create;

public class AggregateNameCreateHandler : CommandHandler<AggregateNameCreateCommand, Guid>
{
    private readonly IAggregateNameCommandRepository _commandRepository;

    public AggregateNameCreateHandler(ArqomServices arqomServices, IAggregateNameCommandRepository commandRepository)
        : base(arqomServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult<Guid>> Handle(AggregateNameCreateCommand command)
    {
        var parameter = _arqomServices.MapperFacade.Map<AggregateNameCreateCommand, AggregateNameCreateParameter>(command);

        AggregateName entity = new(parameter);

        await _commandRepository.InsertAsync(entity);

        return await OkAsync(entity.BusinessId.Value);
    }
}