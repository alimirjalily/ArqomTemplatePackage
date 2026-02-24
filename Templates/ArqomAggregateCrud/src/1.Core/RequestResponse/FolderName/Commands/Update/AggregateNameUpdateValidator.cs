using FluentValidation;

namespace ArqomTemplate.Core.RequestResponse.FolderName.Commands.Update;

public sealed class AggregateNameUpdateValidator : AbstractValidator<AggregateNameUpdateCommand>
{
    public AggregateNameUpdateValidator()
    {
    }
}