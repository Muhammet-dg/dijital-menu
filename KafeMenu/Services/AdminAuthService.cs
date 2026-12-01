using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using KafeMenu.Options;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;

namespace KafeMenu.Services;

/// <summary>
/// Admin giriş bilgilerini doğrulayan ve oturum kimliği (ClaimsPrincipal) üreten servis.
/// </summary>
public sealed class AdminAuthService : IAdminAuthService
{
    private readonly AdminAccountOptions _adminOptions;

    public AdminAuthService(IOptions<AdminAccountOptions> adminOptions)
    {
        _adminOptions = adminOptions.Value;
    }

    public bool ValidateCredentials(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(_adminOptions.Username) || string.IsNullOrWhiteSpace(_adminOptions.Password))
        {
            return false;
        }

        var isUsernameValid = FixedTimeEquals(username.Trim(), _adminOptions.Username.Trim());
        var isPasswordValid = FixedTimeEquals(password, _adminOptions.Password);

        return isUsernameValid && isPasswordValid;
    }

    public ClaimsPrincipal CreateAdminPrincipal()
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, _adminOptions.Username),
            new(ClaimTypes.Name, _adminOptions.DisplayName),
            new(ClaimTypes.Role, "Admin")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }

    /// <summary>
    /// İki metni sabit sürede karşılaştırır (zamanlama saldırılarına / timing attack karşı koruma).
    /// </summary>
    private static bool FixedTimeEquals(string left, string right)
    {
        var leftBytes = Encoding.UTF8.GetBytes(left);
        var rightBytes = Encoding.UTF8.GetBytes(right);

        return leftBytes.Length == rightBytes.Length
               && CryptographicOperations.FixedTimeEquals(leftBytes, rightBytes);
    }
}
