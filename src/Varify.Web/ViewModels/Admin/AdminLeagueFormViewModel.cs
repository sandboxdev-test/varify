using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Varify.Web.ViewModels.Admin;

public class AdminLeagueFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Lig adı zorunludur.")]
    [MaxLength(100, ErrorMessage = "Lig adı en fazla 100 karakter olabilir.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Ülke bilgisi zorunludur.")]
    [MaxLength(100, ErrorMessage = "Ülke bilgisi en fazla 100 karakter olabilir.")]
    public string Country { get; set; } = "Türkiye";

    public string? LogoUrl { get; set; }

    public IFormFile? LogoFile { get; set; }

    [MaxLength(120, ErrorMessage = "Slug en fazla 120 karakter olabilir.")]
    public string? Slug { get; set; }
}
