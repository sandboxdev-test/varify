using Varify.Domain.Enums;

namespace Varify.Application.DTOs.MatchOfficials;

public class MatchOfficialCreateDto
{
    public string FullName { get; set; } = null!;

    public MatchOfficialType Type { get; set; }
}
