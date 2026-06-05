using ZinkFutbol.Application.DTOs.Comments;
using ZinkFutbol.Application.DTOs.Media;
using ZinkFutbol.Application.DTOs.Votes;

namespace ZinkFutbol.Application.DTOs.Incidents;

public class IncidentDetailDto
{
    public int Id { get; set; }

    public int MatchId { get; set; }

    public string MatchTitle { get; set; } = null!;

    public string LeagueName { get; set; } = null!;

    public string SeasonName { get; set; } = null!;

    public int Minute { get; set; }

    public int? ExtraMinute { get; set; }

    public string IncidentType { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string RefereeDecision { get; set; } = null!;

    public string VarDecision { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int CommentCount { get; set; }

    public int YesVoteCount { get; set; }

    public int NoVoteCount { get; set; }

    public DateTime CreatedAt { get; set; }

    public VoteSummaryDto? VoteSummary { get; set; }

    public List<MediaFileDto> MediaFiles { get; set; } = [];

    public List<CommentDto> Comments { get; set; } = [];
}