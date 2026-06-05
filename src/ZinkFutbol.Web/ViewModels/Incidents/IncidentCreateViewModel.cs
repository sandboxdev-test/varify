using System.ComponentModel.DataAnnotations;
using ZinkFutbol.Domain.Enums;

namespace ZinkFutbol.Web.ViewModels.Incidents;

public class IncidentCreateViewModel
{
    public int MatchId { get; set; }

    public string? MatchTitle { get; set; }

    [Required(ErrorMessage = "Dakika bilgisi zorunludur.")]
    [Range(1, 130, ErrorMessage = "Dakika bilgisi 1 ile 130 arasında olmalıdır.")]
    public int Minute { get; set; }

    [Range(1, 30, ErrorMessage = "Uzatma dakikası 1 ile 30 arasında olmalıdır.")]
    public int? ExtraMinute { get; set; }

    [Required(ErrorMessage = "Pozisyon türü zorunludur.")]
    public IncidentType IncidentType { get; set; }

    [Required(ErrorMessage = "Başlık zorunludur.")]
    [MaxLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
    public string Title { get; set; } = null!;

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [MaxLength(2000, ErrorMessage = "Açıklama en fazla 2000 karakter olabilir.")]
    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "Hakem kararı zorunludur.")]
    public RefereeDecision RefereeDecision { get; set; }

    [Required(ErrorMessage = "VAR kararı zorunludur.")]
    public VarDecision VarDecision { get; set; }
}