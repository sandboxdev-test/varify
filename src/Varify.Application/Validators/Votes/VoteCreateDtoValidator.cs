using FluentValidation;
using Varify.Application.DTOs.Votes;
using Varify.Domain.Enums;

namespace Varify.Application.Validators.Votes;

public class VoteCreateDtoValidator : AbstractValidator<VoteCreateDto>
{
    public VoteCreateDtoValidator()
    {
        RuleFor(x => x.VoteType)
            .Must(x => x == VoteType.Yes || x == VoteType.No)
            .WithMessage("Oy tipi sadece Yes veya No olabilir.");
    }
}
