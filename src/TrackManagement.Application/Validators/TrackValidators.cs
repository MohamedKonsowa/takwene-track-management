using FluentValidation;
using TrackManagement.Application.DTOs;
using TrackManagement.Domain.Enums;

namespace TrackManagement.Application.Validators;

public class CreateTrackRequestValidator : AbstractValidator<CreateTrackRequest>
{
    public CreateTrackRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ArtistId).GreaterThan(0);
        RuleFor(x => x.Genre).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ReleaseDate).NotEmpty();

        // ISRC: 2-letter country + 3-char registrant + 2-digit year + 5-digit number, e.g. EGA0A2400001
        RuleFor(x => x.Isrc)
            .NotEmpty()
            .Matches("^[A-Z]{2}[A-Z0-9]{3}[0-9]{7}$")
            .WithMessage("ISRC must be 12 characters like 'EGA0A2400001' (uppercase, no dashes).");
    }
}

public class TrackFilterValidator : AbstractValidator<TrackFilter>
{
    public TrackFilterValidator()
    {
        RuleFor(x => x.ArtistId).GreaterThan(0).When(x => x.ArtistId.HasValue);
        RuleFor(x => x.Genre).MaximumLength(50);
        RuleFor(x => x.Status)
            .Must(StatusNames.IsTrackStatus)
            .When(x => !string.IsNullOrWhiteSpace(x.Status))
            .WithMessage("Status must be one of: draft, submitted, distributed.");
    }
}

public class DistributeTrackRequestValidator : AbstractValidator<DistributeTrackRequest>
{
    public DistributeTrackRequestValidator()
    {
        RuleFor(x => x.DspIds)
            .Cascade(CascadeMode.Stop) // stop at the first failure (avoids a null check crash)
            .NotEmpty().WithMessage("At least one DSP id is required.")
            .Must(ids => ids.Distinct().Count() == ids.Count).WithMessage("DSP ids must not repeat.");

        RuleForEach(x => x.DspIds).GreaterThan(0);
    }
}

public class UpdateTrackStatusRequestValidator : AbstractValidator<UpdateTrackStatusRequest>
{
    public UpdateTrackStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(StatusNames.IsTrackStatus)
            .WithMessage("Status must be one of: draft, submitted, distributed.");
    }
}

internal static class StatusNames
{
    /// <summary>Accepts names only ("draft", "Submitted"), not numbers like "1".</summary>
    public static bool IsTrackStatus(string? value) =>
        Enum.GetNames<TrackStatus>().Contains(value?.Trim(), StringComparer.OrdinalIgnoreCase);
}
