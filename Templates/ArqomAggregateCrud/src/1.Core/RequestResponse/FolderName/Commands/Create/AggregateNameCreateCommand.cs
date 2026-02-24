using Arqom.Core.RequestResponse.Commands;

namespace ArqomTemplate.Core.RequestResponse.FolderName.Commands.Create;

public sealed class AggregateNameCreateCommand : ICommand<Guid>
{
    public Guid BusinessId { get; set; }

}