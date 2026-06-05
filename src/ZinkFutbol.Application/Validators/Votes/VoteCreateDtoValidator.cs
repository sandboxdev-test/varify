using FluentValidation;
using ZinkFutbol.Application.DTOs.Votes;
using ZinkFutbol.Domain.Enums;

namespace ZinkFutbol.Application.Validators.Votes;

public class VoteCreateDtoValidator : AbstractValidator<VoteCreateDto>
{
    public VoteCreateDtoValidator()
    {
        RuleFor(x => x.VoteType)
            .Must(x => x == VoteType.Yes || x == VoteType.No)
            .WithMessage("Oy tipi sadece Yes veya No olabilir.");
    }
}