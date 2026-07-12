namespace Varify.Infrastructure.Email;

public class SmtpOptions
{
    public string Host { get; set; } = "smtp.gmail.com";

    public int Port { get; set; } = 587;

    public bool EnableStartTls { get; set; } = true;

    public string User { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string FromAddress { get; set; } = null!;

    public string FromName { get; set; } = "Varify";

    public string PublicBaseUrl { get; set; } = "https://localhost:5001";
}
