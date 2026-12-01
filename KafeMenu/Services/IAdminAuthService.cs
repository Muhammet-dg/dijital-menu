using System.Security.Claims;

namespace KafeMenu.Services;

/// <summary>
/// Admin kimlik doğrulama işlemlerini soyutlayan servis sözleşmesi.
/// </summary>
public interface IAdminAuthService
{
    /// <summary>
    /// Verilen kullanıcı adı ve şifrenin tanımlı admin bilgileriyle eşleşip eşleşmediğini kontrol eder.
    /// </summary>
    bool ValidateCredentials(string username, string password);

    /// <summary>
    /// Doğrulanmış admin kullanıcısı için oturum (Cookie) kimliği oluşturur.
    /// </summary>
    ClaimsPrincipal CreateAdminPrincipal();
}
