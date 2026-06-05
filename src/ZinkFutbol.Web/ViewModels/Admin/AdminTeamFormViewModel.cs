using System.ComponentModel.DataAnnotations;

namespace ZinkFutbol.Web.ViewModels.Admin;

public class AdminTeamFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Takım adı zorunludur.")]
    [MaxLength(100, ErrorMessage = "Takım adı en fazla 100 karakter olabilir.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Kısa ad zorunludur.")]
    [MaxLength(10, ErrorMessage = "Kısa ad en fazla 10 karakter olabilir.")]
    public string ShortName { get; set; } = null!;

    [MaxLength(500, ErrorMessage = "Logo URL en fazla 500 karakter olabilir.")]
    public string? LogoUrl { get; set; }

    [MaxLength(20, ErrorMessage = "Ana renk en fazla 20 karakter olabilir.")]
    public string? PrimaryColor { get; set; }

    [MaxLength(20, ErrorMessage = "İkincil renk en fazla 20 karakter olabilir.")]
    public string? SecondaryColor { get; set; }

    [MaxLength(120, ErrorMessage = "Slug en fazla 120 karakter olabilir.")]
    public string? Slug { get; set; }
}