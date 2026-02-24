using Arqom.Core.Domain.Entities;
using ArqomTemplate.Core.Domain.FolderName.Events;
using ArqomTemplate.Core.Domain.FolderName.Parameters;

namespace ArqomTemplate.Core.Domain.FolderName.Entities;

public sealed class AggregateName : AggregateRoot<int>
{
    #region Properties

    #endregion

    #region Constructors
    private AggregateName()
    {

    }
    public AggregateName(AggregateNameCreateParameter parameter)
    {
        BusinessId = parameter.BusinessId;
        AddEvent(new AggregateNameCreated(BusinessId.Value));
    }
    #endregion

    #region Commands
    public void Update(AggregateNameUpdateParameter parameter)
    {
        AddEvent(new AggregateNameUpdated(BusinessId.Value));
    }

    public void Delete()
    {
        AddEvent(new AggregateNameDeleted(BusinessId.Value));
    }
    #endregion
}