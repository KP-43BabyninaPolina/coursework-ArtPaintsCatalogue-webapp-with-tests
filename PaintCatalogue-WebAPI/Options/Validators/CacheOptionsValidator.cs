using Microsoft.Extensions.Options;

namespace PaintCatalogue_WebAPI.Options.Validators;

public class CacheOptionsValidator : IValidateOptions<CacheOptions>
{
    public ValidateOptionsResult Validate(string? name, CacheOptions options)
    {
        var failures = new List<string>();

        ValidateEntry(nameof(options.Brands), options.Brands, failures);
        ValidateEntry(nameof(options.Pigments), options.Pigments, failures);
        ValidateEntry(nameof(options.Paints), options.Paints, failures);
        ValidateEntry(nameof(options.BrandPaints), options.BrandPaints, failures);
        ValidateEntry(nameof(options.PigmentPaints), options.PigmentPaints, failures);

        return failures.Count > 0
            ? ValidateOptionsResult.Fail(failures)
            : ValidateOptionsResult.Success;
    }

    private static void ValidateEntry(string sectionName, CacheEntrySettings? settings, List<string> failures)
    {
        if (settings is null)
        {
            failures.Add($"{CacheOptions.SectionName}:{sectionName} configuration section is missing.");
            return;
        }

        if (settings.AbsoluteExpirationSeconds <= 0)
        {
            failures.Add($"{CacheOptions.SectionName}:{sectionName}:AbsoluteExpirationSeconds must be greater than 0.");
        }

        if (settings.SlidingExpirationSeconds <= 0)
        {
            failures.Add($"{CacheOptions.SectionName}:{sectionName}:SlidingExpirationSeconds must be greater than 0.");
        }

        if (settings.SlidingExpirationSeconds > settings.AbsoluteExpirationSeconds)
        {
            failures.Add(
                $"{CacheOptions.SectionName}:{sectionName}:SlidingExpirationSeconds ({settings.SlidingExpirationSeconds}s) " +
                $"cannot exceed AbsoluteExpirationSeconds ({settings.AbsoluteExpirationSeconds}s).");
        }
    }
}