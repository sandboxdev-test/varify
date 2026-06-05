using ZinkFutbol.Domain.Enums;

namespace ZinkFutbol.Application.DTOs.Votes;

public class VoteCreateDto
{
    public VoteType VoteType { get; set; }
}