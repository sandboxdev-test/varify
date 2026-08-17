using FluentValidation;
using Varify.Application.DTOs.Matches;

namespace Varify.Application.Validators.Matches;

public class MatchCreateDtoValidator : AbstractValidator<MatchCreateDto>
{
    public MatchCreateDtoValidator()
    {
        RuleFor(x => x.SeasonId)
            .GreaterThan(0).WithMessage("Sezon seçimi zorunludur.");

        RuleFor(x => x.HomeTeamId)
            .GreaterThan(0).WithMessage("Ev sahibi takım seçimi zorunludur.");

        RuleFor(x => x.AwayTeamId)
            .GreaterThan(0).WithMessage("Deplasman takımı seçimi zorunludur.");

        RuleFor(x => x)
            .Must(x => x.HomeTeamId != x.AwayTeamId)
            .WithMessage("Ev sahibi ve deplasman takımı aynı olamaz.");

        RuleFor(x => x.MatchDate)
            .NotEmpty().WithMessage("Maç tarihi zorunludur.");

        RuleFor(x => x.StadiumName)
            .MaximumLength(150).WithMessage("Stadyum adı en fazla 150 karakter olabilir.");

        RuleFor(x => x.RefereeName)
            .MaximumLength(100).WithMessage("Hakem adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.VarRefereeName)
            .MaximumLength(100).WithMessage("VAR hakemi adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.AssistantReferee1Name)
            .MaximumLength(100).WithMessage("1. yardımcı hakem adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.AssistantReferee2Name)
            .MaximumLength(100).WithMessage("2. yardımcı hakem adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.FourthOfficialName)
            .MaximumLength(100).WithMessage("Dördüncü hakem adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.AvarRefereeName)
            .MaximumLength(100).WithMessage("AVAR hakemi adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.ObserverName)
            .MaximumLength(100).WithMessage("Gözlemci adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.Delegate1Name)
            .MaximumLength(100).WithMessage("1. temsilci adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.Delegate2Name)
            .MaximumLength(100).WithMessage("2. temsilci adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.Delegate3Name)
            .MaximumLength(100).WithMessage("3. temsilci adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.Delegate4Name)
            .MaximumLength(100).WithMessage("4. temsilci adı en fazla 100 karakter olabilir.");
    }
}
