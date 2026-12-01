namespace KafeMenu.Options;

/// <summary>
/// appsettings.json içindeki "AdminAccount" bölümünü tip güvenli (strongly-typed) olarak temsil eder.
/// </summary>
public sealed class AdminAccountOptions
{
    public const string SectionName = "AdminAccount";

    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string DisplayName { get; set; } = "Yönetici";
}
