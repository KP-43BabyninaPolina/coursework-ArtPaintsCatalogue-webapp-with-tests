using FluentValidation;
using PaintCatalogue_WebAPI.Dtos.Paint;

namespace PaintCatalogue_WebAPI.Dtos.Validators;

public class PaintValidator : AbstractValidator<PaintCreateDto>
{
    public PaintValidator()
    {
        RuleFor(x => x.ColorCode)
            .NotEmpty()
            .Matches(@"^\d{3}$")
            .WithMessage("Color code must consist of exactly 3 digits (e.g., '007', '125').");
        
        RuleFor(x => x.ColorName)
            .NotEmpty()
            .Length(2, 50);

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Unknown paint type specified.");

        RuleFor(x => x.Transparency)
            .IsInEnum().WithMessage("Unknown transparency type specified.");

        RuleFor(x => x.Price).GreaterThan(0);

        RuleFor(x => x.Volume).GreaterThan(0);

        RuleFor(x => x.Lightfastness).InclusiveBetween(1, 5);

        RuleFor(x => x.BrandId).GreaterThanOrEqualTo(1);

        RuleFor(x => x.Ingredients)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(list => list.Count <= 5)
            .WithMessage("A paint can have no more than 5 ingredients.")
            .Must(list => list.Select(i => i.PigmentId).Distinct().Count() == list.Count)
            .WithMessage("A pigment can only be listed once per paint.")
            .Must(list => list.Count(i => i.IsPrimary) <= 1)
            .WithMessage("A paint can have no more than one primary pigment.");

        RuleForEach(x => x.Ingredients)
            .ChildRules(ingredient => ingredient.RuleFor(x => x.PigmentId).GreaterThanOrEqualTo(1));
    }
}