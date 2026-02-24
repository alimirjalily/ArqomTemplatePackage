using Arqom.Core.Domain.Events;

namespace ArqomTemplate.Core.Domain.FolderName.Events;

public sealed record AggregateNameCreated(Guid BusinessId) : IDomainEvent;