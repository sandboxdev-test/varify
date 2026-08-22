using Microsoft.AspNetCore.Mvc.Rendering;
using Varify.Domain.Enums;

namespace Varify.Web.Helpers;

public static class TurkishTextHelper
{
    public static string IncidentType(string? value)
    {
        return value switch
        {
            "Penalty" => "Penaltı",
            "RedCard" => "Kırmızı Kart",
            "YellowCard" => "Sarı Kart",
            "Offside" => "Ofsayt",
            "Foul" => "Faul",
            "VarIntervention" => "VAR Müdahalesi",
            "Handball" => "Elle Oynama",
            "Goal" => "Gol",
            "GoalDecision" => "Gol Kararı",
            "CardDecision" => "Kart Kararı",
            "Objection" => "İtiraz",
            "Other" => "Diğer",
            _ => value ?? "-"
        };
    }

    public static string FormatMinute(int? minute, int? extraMinute)
    {
        if (!minute.HasValue)
        {
            return "-";
        }

        return extraMinute.HasValue ? $"{minute}+{extraMinute}'" : $"{minute}'";
    }

    public static string RefereeDecision(string? value)
    {
        return value switch
        {
            // Eski/önceki muhtemel enum değerleri
            "Penalty" => "Penaltı",
            "NoPenalty" => "Penaltı Değil",
            "Goal" => "Gol",
            "NoGoal" => "Gol Değil",
            "RedCard" => "Kırmızı Kart",
            "YellowCard" => "Sarı Kart",
            "SecondYellowCard" => "İkinci Sarı Kart",
            "PlayOn" => "Devam",
            "Foul" => "Faul",
            "Offside" => "Ofsayt",
            "CancelledGoal" => "Gol İptali",

            // Sende dropdown'da görünen güncel enum değerleri
            "NoDecision" => "Karar Yok",
            "PenaltyGiven" => "Penaltı Verildi",
            "PenaltyNotGiven" => "Penaltı Verilmedi",
            "GoalGiven" => "Gol Verildi",
            "GoalCancelled" => "Gol İptal Edildi",
            "FoulGiven" => "Faul Verildi",
            "OffsideGiven" => "Ofsayt Verildi",

            "Other" => "Diğer",
            _ => value ?? "-"
        };
    }

    public static string VarDecision(string? value)
    {
        return value switch
        {
            "NotChecked" => "VAR Kontrolü Yok",
            "CheckCompleted" => "VAR Kontrolü Tamamlandı",
            "ReviewRecommended" => "İnceleme Önerildi",
            "DecisionChanged" => "Karar Değişti",
            "DecisionConfirmed" => "Karar Onaylandı",
            "NoIntervention" => "Müdahale Yok",
            "OnFieldReview" => "Saha Kenarı İncelemesi",
            "Other" => "Diğer",
            _ => value ?? "-"
        };
    }

    public static string IncidentStatus(string? value)
    {
        return value switch
        {
            "PendingApproval" => "Onay Bekliyor",
            "Approved" => "Onaylandı",
            "Rejected" => "Reddedildi",
            _ => value ?? "-"
        };
    }

    public static string AuditAction(string? value)
    {
        return value switch
        {
            "IncidentApproved" => "Pozisyon Onaylandı",
            "IncidentRejected" => "Pozisyon Reddedildi",
            "IncidentDeleted" => "Pozisyon Silindi",
            "CommentDeleted" => "Yorum Silindi",
            "MediaApproved" => "Medya Onaylandı",
            "MediaRejected" => "Medya Reddedildi",
            "MediaDeleted" => "Medya Kalıcı Olarak Silindi",
            "UserRoleChanged" => "Kullanıcı Rolü Değiştirildi",
            "UserBanned" => "Kullanıcı Engellendi",
            "UserUnbanned" => "Kullanıcının Engeli Kaldırıldı",
            "MatchDeleted" => "Maç Silindi",
            "MatchPermanentlyDeleted" => "Maç Kalıcı Olarak Silindi",
            "MatchRestored" => "Maç Geri Yüklendi",
            "MatchVisibilityChanged" => "Maç Görünürlüğü Değiştirildi",
            "UserZinkMembershipChanged" => "Kullanıcının ZINK Üyeliği Değiştirildi",
            _ => value ?? "-"
        };
    }

    public static string MediaStatus(string? value)
    {
        return value switch
        {
            "Pending" => "Onay Bekliyor",
            "Approved" => "Onaylandı",
            "Rejected" => "Reddedildi",
            _ => value ?? "-"
        };
    }

    public static string MatchStatus(string? value)
    {
        return value switch
        {
            "Scheduled" => "Planlandı",
            "Live" => "Canlı",
            "Finished" => "Tamamlandı",
            "Postponed" => "Ertelendi",
            "Cancelled" => "İptal Edildi",
            _ => value ?? "-"
        };
    }

    public static string VoteType(string? value)
    {
        return value switch
        {
            "Yes" => "Evet",
            "No" => "Hayır",
            _ => value ?? "-"
        };
    }

    public static string MatchVisibility(string? value)
    {
        return value switch
        {
            "Public" => "Herkese Açık",
            "ZinkOnly" => "Sadece ZINK",
            _ => value ?? "-"
        };
    }

    public static string MatchOfficialType(string? value)
    {
        return value switch
        {
            "Referee" => "Hakem",
            "Observer" => "Gözlemci",
            _ => value ?? "-"
        };
    }

    public static string Role(string? value)
    {
        return value switch
        {
            "Admin" => "Yönetici",
            "Moderator" => "Moderatör",
            "User" => "Kullanıcı",
            _ => value ?? "-"
        };
    }

    public static string StatusBadgeClass(string? value)
    {
        return value switch
        {
            "Approved" => "zf-badge-green",
            "Rejected" => "zf-badge-red",
            "PendingApproval" => "zf-badge-yellow",
            "Pending" => "zf-badge-yellow",
            "Scheduled" => "zf-badge-yellow",
            "Live" => "zf-badge-green",
            "Finished" => "zf-badge-green",
            "Postponed" => "zf-badge-yellow",
            "Cancelled" => "zf-badge-red",
            _ => "zf-badge-green"
        };
    }

    public static List<SelectListItem> IncidentTypeOptions(IncidentType selectedValue)
    {
        return Enum.GetValues<IncidentType>()
            .Select(value => new SelectListItem
            {
                Value = value.ToString(),
                Text = IncidentType(value.ToString()),
                Selected = value == selectedValue
            })
            .ToList();
    }

    public static List<SelectListItem> RefereeDecisionOptions(RefereeDecision selectedValue)
    {
        return Enum.GetValues<RefereeDecision>()
            .Select(value => new SelectListItem
            {
                Value = value.ToString(),
                Text = RefereeDecision(value.ToString()),
                Selected = value == selectedValue
            })
            .ToList();
    }

    public static List<SelectListItem> VarDecisionOptions(VarDecision selectedValue)
    {
        return Enum.GetValues<VarDecision>()
            .Select(value => new SelectListItem
            {
                Value = value.ToString(),
                Text = VarDecision(value.ToString()),
                Selected = value == selectedValue
            })
            .ToList();
    }

    public static List<SelectListItem> MatchVisibilityOptions(MatchVisibility selectedValue)
    {
        return Enum.GetValues<MatchVisibility>()
            .Select(value => new SelectListItem
            {
                Value = value.ToString(),
                Text = MatchVisibility(value.ToString()),
                Selected = value == selectedValue
            })
            .ToList();
    }

    public static List<SelectListItem> MatchOfficialTypeOptions(MatchOfficialType selectedValue)
    {
        return Enum.GetValues<MatchOfficialType>()
            .Select(value => new SelectListItem
            {
                Value = value.ToString(),
                Text = MatchOfficialType(value.ToString()),
                Selected = value == selectedValue
            })
            .ToList();
    }
}
