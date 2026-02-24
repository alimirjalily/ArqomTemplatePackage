using Arqom.Core.RequestResponse.Commands;

namespace ArqomTemplate.Core.RequestResponse.FolderName.Commands.Update;

public sealed class AggregateNameUpdateCommand : ICommand
{
    public int Id { get; set; }

}