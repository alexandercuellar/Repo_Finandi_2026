using FluentValidation;

namespace Application.Features.Regions.commandas.UpdateRegionCommand
{
    public class UpdateRegionCommandValidator:AbstractValidator<UpdateRegionCommand>
    {
        public UpdateRegionCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("{PropertyName} no puede ser nulo");
            RuleFor(x => x.Name).NotEmpty().WithMessage("{PropertyName} no puede ser vacio")
            .MaximumLength(400).WithMessage("{PropertyName} no debe exceder de {MaxLength}");
            RuleFor(x => x.Description).NotEmpty().WithMessage("{PropertyName} no puede ser vacio");
        }
    }
}
