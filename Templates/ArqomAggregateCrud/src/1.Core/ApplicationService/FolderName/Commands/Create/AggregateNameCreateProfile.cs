using AutoMapper;
using ArqomTemplate.Core.Domain.FolderName.Parameters;
using ArqomTemplate.Core.RequestResponse.FolderName.Commands.Create;

namespace ArqomTemplatePackage.templates.ArqomAggregateCrud.src._1.Core.ApplicationService.FolderName.Commands.Create;

public class AggregateNameCreateProfile: Profile
{
    public AggregateNameCreateProfile()
    {
        CreateMap<AggregateNameCreateCommand, AggregateNameCreateParameter>().ReverseMap();
    }

}

