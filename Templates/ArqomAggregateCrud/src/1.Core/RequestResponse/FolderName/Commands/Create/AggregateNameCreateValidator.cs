using FluentValidation;

namespace ArqomTemplate.Core.RequestResponse.FolderName.Commands.Create;

public sealed class AggregateNameCreateValidator : AbstractValidator<AggregateNameCreateCommand>
{
    public AggregateNameCreateValidator()
    {
    }
}