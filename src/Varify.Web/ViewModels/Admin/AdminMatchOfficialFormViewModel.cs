using System.ComponentModel.DataAnnotations;
using Varify.Domain.Enums;

namespace Varify.Web.ViewModels.Admin;

public class AdminMatchOfficialFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "İsim zorunludur.")]
    [MaxLength(100, ErrorMessage = "İsim en fazla 100 karakter olabilir.")]
    public string FullName { get; set; } = null!;

    public MatchOfficialType Type { get; set; } = MatchOfficialType.Referee;
}
