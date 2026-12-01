using System.ComponentModel.DataAnnotations;

namespace KafeMenu.Models;

/// <summary>
/// Admin giriş formundan gelen verileri taşıyan ve doğrulayan ViewModel.
/// </summary>
public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Kullanıcı adı alanı zorunludur.")]
    [Display(Name = "Kullanıcı Adı")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre alanı zorunludur.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Kullanıcı yetkisiz bir sayfadan yönlendirildiyse, giriş sonrası döneceği yerel URL.
    /// </summary>
    public string? ReturnUrl { get; set; }
}
