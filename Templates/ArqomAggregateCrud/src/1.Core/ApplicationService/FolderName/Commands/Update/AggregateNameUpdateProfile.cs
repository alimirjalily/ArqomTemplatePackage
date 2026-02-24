using AutoMapper;
using ArqomTemplate.Core.Domain.FolderName.Parameters;
using ArqomTemplate.Core.RequestResponse.FolderName.Commands.Update;

namespace ArqomTemplatePackage.templates.ArqomAggregateCrud.src._1.Core.ApplicationService.FolderName.Commands.Update;

public class AggregateNameUpdateProfile: Profile
{
    public AggregateNameUpdateProfile()
    {
        CreateMap<AggregateNameUpdateCommand, AggregateNameUpdateParameter>().ReverseMap();
    }
}
