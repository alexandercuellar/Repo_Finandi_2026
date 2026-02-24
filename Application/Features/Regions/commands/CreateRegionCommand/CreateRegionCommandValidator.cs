using FluentValidation;

namespace Application.Features.Regions.commandas.CreateRegionCommand
{
    public class CreateRegionCommandValidator : AbstractValidator<CreateRegionCommand>
    {
        public CreateRegionCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("{PropertyName} no puede ser vacio")
            .MaximumLength(400)
            .WithMessage("{PropertyName} no debe exceder de {MaxLength}");
            RuleFor(x => x.Description).NotEmpty().WithMessage("{PropertyName} no puede ser vacio");
        }
    }
}
