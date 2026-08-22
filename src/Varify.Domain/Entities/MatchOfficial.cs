using Varify.Domain.Common;
using Varify.Domain.Enums;

namespace Varify.Domain.Entities;

public class MatchOfficial : AuditableEntity
{
    public string FullName { get; set; } = null!;

    public MatchOfficialType Type { get; set; }
}
