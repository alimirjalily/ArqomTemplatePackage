using Arqom.Core.Domain.Events;

namespace ArqomTemplate.Core.Domain.FolderName.Events;

public sealed record AggregateNameDeleted(Guid BusinessId) : IDomainEvent;