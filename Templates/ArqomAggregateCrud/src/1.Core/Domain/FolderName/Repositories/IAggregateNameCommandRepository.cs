using Arqom.Core.Domain.Repositories;
using ArqomTemplate.Core.Domain.FolderName.Entities;

namespace ArqomTemplate.Core.Domain.FolderName.Repositories;

public interface IAggregateNameCommandRepository : ICommandRepository<AggregateName, int>
{
}