using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Varify.Domain.Enums;

namespace Varify.Web.ViewModels.Admin;

public class AdminMatchEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Sezon seçimi zorunludur.")]
    public int SeasonId { get; set; }

    [Required(ErrorMessage = "Ev sahibi takım seçimi zorunludur.")]
    public int HomeTeamId { get; set; }

    [Required(ErrorMessage = "Deplasman takımı seçimi zorunludur.")]
    public int AwayTeamId { get; set; }

    [Required(ErrorMessage = "Maç tarihi zorunludur.")]
    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    public DateTime MatchDate { get; set; }

    [Range(0, 99, ErrorMessage = "Ev sahibi skoru 0 ile 99 arasında olmalıdır.")]
    public int? HomeScore { get; set; }

    [Range(0, 99, ErrorMessage = "Deplasman skoru 0 ile 99 arasında olmalıdır.")]
    public int? AwayScore { get; set; }

    [MaxLength(150, ErrorMessage = "Stadyum adı en fazla 150 karakter olabilir.")]
    public string? StadiumName { get; set; }

    [MaxLength(100, ErrorMessage = "Hakem adı en fazla 100 karakter olabilir.")]
    public string? RefereeName { get; set; }

    [MaxLength(100, ErrorMessage = "VAR hakemi adı en fazla 100 karakter olabilir.")]
    public string? VarRefereeName { get; set; }

    [MaxLength(100, ErrorMessage = "1. yardımcı hakem adı en fazla 100 karakter olabilir.")]
    public string? AssistantReferee1Name { get; set; }

    [MaxLength(100, ErrorMessage = "2. yardımcı hakem adı en fazla 100 karakter olabilir.")]
    public string? AssistantReferee2Name { get; set; }

    [MaxLength(100, ErrorMessage = "Dördüncü hakem adı en fazla 100 karakter olabilir.")]
    public string? FourthOfficialName { get; set; }

    [MaxLength(100, ErrorMessage = "AVAR hakemi adı en fazla 100 karakter olabilir.")]
    public string? AvarRefereeName { get; set; }

    [MaxLength(100, ErrorMessage = "Gözlemci adı en fazla 100 karakter olabilir.")]
    public string? ObserverName { get; set; }

    [MaxLength(100, ErrorMessage = "1. temsilci adı en fazla 100 karakter olabilir.")]
    public string? Delegate1Name { get; set; }

    [MaxLength(100, ErrorMessage = "2. temsilci adı en fazla 100 karakter olabilir.")]
    public string? Delegate2Name { get; set; }

    [MaxLength(100, ErrorMessage = "3. temsilci adı en fazla 100 karakter olabilir.")]
    public string? Delegate3Name { get; set; }

    [MaxLength(100, ErrorMessage = "4. temsilci adı en fazla 100 karakter olabilir.")]
    public string? Delegate4Name { get; set; }

    public MatchVisibility Visibility { get; set; } = MatchVisibility.ZinkOnly;

    public List<SelectListItem> SeasonOptions { get; set; } = [];

    public List<SelectListItem> TeamOptions { get; set; } = [];

    public List<string> RefereeOptions { get; set; } = [];

    public List<string> ObserverOptions { get; set; } = [];

    public List<string> StadiumOptions { get; set; } = [];
}
