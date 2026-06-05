using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ZinkFutbol.Web.ViewModels.Admin;

public class AdminSeasonFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Lig seçimi zorunludur.")]
    public int LeagueId { get; set; }

    [Required(ErrorMessage = "Sezon adı zorunludur.")]
    [MaxLength(50, ErrorMessage = "Sezon adı en fazla 50 karakter olabilir.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Başlangıç tarihi zorunludur.")]
    public DateTime StartDate { get; set; } = new(DateTime.Now.Year, 8, 1);

    [Required(ErrorMessage = "Bitiş tarihi zorunludur.")]
    public DateTime EndDate { get; set; } = new(DateTime.Now.Year + 1, 6, 30);

    public bool IsActive { get; set; }

    public List<SelectListItem> LeagueOptions { get; set; } = [];
}