using FluentValidation;
using ZinkFutbol.Application.DTOs.Incidents;

namespace ZinkFutbol.Application.Validators.Incidents;

public class IncidentCreateDtoValidator : AbstractValidator<IncidentCreateDto>
{
    public IncidentCreateDtoValidator()
    {
        RuleFor(x => x.MatchId)
            .GreaterThan(0).WithMessage("Maç seçimi zorunludur.");

        RuleFor(x => x.Minute)
            .InclusiveBetween(1, 130)
            .WithMessage("Dakika bilgisi 1 ile 130 arasında olmalıdır.");

        RuleFor(x => x.ExtraMinute)
            .GreaterThan(0)
            .When(x => x.ExtraMinute.HasValue)
            .WithMessage("Uzatma dakikası 0'dan büyük olmalıdır.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Pozisyon başlığı zorunludur.")
            .MaximumLength(200).WithMessage("Pozisyon başlığı en fazla 200 karakter olabilir.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Pozisyon açıklaması zorunludur.")
            .MaximumLength(2000).WithMessage("Pozisyon açıklaması en fazla 2000 karakter olabilir.");
    }
}