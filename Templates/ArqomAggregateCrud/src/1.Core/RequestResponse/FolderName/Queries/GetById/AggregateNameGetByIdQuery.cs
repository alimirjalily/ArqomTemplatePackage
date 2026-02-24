using Arqom.Core.RequestResponse.Queries;

namespace ArqomTemplate.Core.RequestResponse.FolderName.Queries.GetById;

public sealed class AggregateNameGetByIdQuery : IQuery<AggregateNameQr?>
{
    public int Id { get; set; }
}