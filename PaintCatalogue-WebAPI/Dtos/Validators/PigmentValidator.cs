using FluentValidation;
using PaintCatalogue_WebAPI.Dtos.Pigment;

namespace PaintCatalogue_WebAPI.Dtos.Validators;

public class PigmentValidator : AbstractValidator<PigmentCreateDto>
{
    public PigmentValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .Matches(@"^[PN](Bk|Br|[YORVBGWM])[1-9]\d{0,2}$");

        RuleFor(x => x.Name)
            .NotEmpty()
            .Length(2, 50);
    }
}