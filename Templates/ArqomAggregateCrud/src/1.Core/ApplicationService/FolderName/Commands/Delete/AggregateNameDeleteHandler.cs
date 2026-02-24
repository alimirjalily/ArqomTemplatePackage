using Arqom.Core.ApplicationServices.Commands;
using Arqom.Core.Domain.Exceptions;
using Arqom.Core.RequestResponse.Commands;
using Arqom.Utilities;
using ArqomTemplate.Core.Domain.FolderName.Entities;
using ArqomTemplate.Core.Domain.FolderName.Repositories;
using ArqomTemplate.Core.RequestResponse.FolderName.Commands.Delete;

namespace ArqomTemplate.Core.ApplicationService.FolderName.Commands.Delete;

public class AggregateNameDeleteHandler : CommandHandler<AggregateNameDeleteCommand>
{
    private readonly IAggregateNameCommandRepository _commandRepository;

    public AggregateNameDeleteHandler(ArqomServices arqomServices, IAggregateNameCommandRepository commandRepository)
        : base(arqomServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(AggregateNameDeleteCommand command)
    {
        AggregateName entity = await _commandRepository.GetAsync(command.Id);

        if (entity is null)
        {
            throw new InvalidEntityStateException("VALIDATION_ERROR_NOT_EXIST", nameof(entity));
        }

        entity.Delete();

        _commandRepository.Delete(entity);

        return Ok();
    }
}