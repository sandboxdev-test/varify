using Varify.Domain.Enums;

namespace Varify.Application.DTOs.MatchOfficials;

public class MatchOfficialDto
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public MatchOfficialType Type { get; set; }
}
