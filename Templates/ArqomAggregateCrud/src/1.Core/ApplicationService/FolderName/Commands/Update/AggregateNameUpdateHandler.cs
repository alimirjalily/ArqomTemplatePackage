using Arqom.Core.ApplicationServices.Commands;
using Arqom.Core.Domain.Exceptions;
using Arqom.Core.RequestResponse.Commands;
using Arqom.Utilities;
using ArqomTemplate.Core.Domain.FolderName.Entities;
using ArqomTemplate.Core.Domain.FolderName.Repositories;
using ArqomTemplate.Core.Domain.FolderName.Parameters;
using ArqomTemplate.Core.RequestResponse.FolderName.Commands.Update;

namespace ArqomTemplate.Core.ApplicationService.FolderName.Commands.Update;

public class AggregateNameUpdateHandler : CommandHandler<AggregateNameUpdateCommand>
{
    private readonly IAggregateNameCommandRepository _commandRepository;

    public AggregateNameUpdateHandler(ArqomServices arqomServices, IAggregateNameCommandRepository commandRepository)
        : base(arqomServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(AggregateNameUpdateCommand command)
    {
        AggregateName entity = await _commandRepository.GetAsync(command.Id);

        if (entity is null)
        {
            throw new InvalidEntityStateException("VALIDATION_ERROR_NOT_EXIST", nameof(entity));
        }

        var parameter = _arqomServices.MapperFacade.Map<AggregateNameUpdateCommand, AggregateNameUpdateParameter>(command);

        entity.Update(parameter);

        return Ok();
    }
}