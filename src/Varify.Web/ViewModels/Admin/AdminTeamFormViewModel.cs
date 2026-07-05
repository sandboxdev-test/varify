using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Varify.Web.ViewModels.Admin;

public class AdminTeamFormViewModel
{
    public int? Id { get; set; }

    public int? LeagueId { get; set; }

    public List<SelectListItem> LeagueOptions { get; set; } = [];

    [Required(ErrorMessage = "Takım adı zorunludur.")]
    [MaxLength(100, ErrorMessage = "Takım adı en fazla 100 karakter olabilir.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Kısa ad zorunludur.")]
    [MaxLength(10, ErrorMessage = "Kısa ad en fazla 10 karakter olabilir.")]
    public string ShortName { get; set; } = null!;

    public string? LogoUrl { get; set; }

    public IFormFile? LogoFile { get; set; }

    [MaxLength(20, ErrorMessage = "Ana renk en fazla 20 karakter olabilir.")]
    [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Ana renk #RRGGBB formatında olmalıdır.")]
    public string? PrimaryColor { get; set; }

    [MaxLength(20, ErrorMessage = "İkincil renk en fazla 20 karakter olabilir.")]
    [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "İkincil renk #RRGGBB formatında olmalıdır.")]
    public string? SecondaryColor { get; set; }
}
