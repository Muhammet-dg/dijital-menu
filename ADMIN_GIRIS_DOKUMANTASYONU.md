# KafeMenu (Aroma Bistro) — Admin Giriş Sistemi & Clean Code Dokümantasyonu

Bu belge, **KafeMenu** dijital menü projesine eklenen **Admin Giriş (Authentication & Authorization)** sisteminin nasıl çalıştığını, hangi dosyaların ne amaçla oluşturulduğunu/güncellendiğini ve kod yazarken hangi **Clean Code (Temiz Kod)** ve **güvenlik** prensiplerinin uygulandığını anlaşılır şekilde açıklar.

---

## 1. Varsayılan Admin Giriş Bilgileri

Admin bilgileri kodun içine sabit (hardcoded) olarak gömülmedi; bunun yerine `KafeMenu/appsettings.json` dosyasından okunacak şekilde yapılandırıldı:

- **Kullanıcı Adı:** `admin`
- **Şifre:** `123456`
- **Görünen İsim:** `Yönetici`

> Bu bilgileri değiştirmek için `KafeMenu/appsettings.json` dosyasındaki `"AdminAccount"` bölümünü düzenlemeniz yeterlidir; C# koduna dokunmanız gerekmez.

---

## 2. Sistem Nasıl Çalışır? (Adım Adım İstek Akışı)

1. **Vitrin Sayfası (`/`):** Herkesin görebileceği halka açık dijital menü sayfasıdır. Giriş yapmamış kullanıcılar sağ üstte **"Admin Girişi"**, giriş yapmış yönetici ise **"Yönetim Paneli"** butonunu görür.
2. **Yetkisiz Erişim Engeli (`/Admin`, `/Admin/Create`, `/Admin/Edit`):** Giriş yapmamış biri doğrudan `/Admin` adresine gitmeye çalışırsa `[Authorize(Roles = "Admin")]` kuralı devreye girer ve kullanıcıyı otomatik olarak `/Account/Login?ReturnUrl=%2FAdmin` adresine yönlendirir.
3. **Giriş Ekranı (`/Account/Login`):**
   - Yönetici zaten giriş yaptıysa giriş ekranını tekrar görmez, doğrudan `/Admin` paneline yönlendirilir.
   - Yanlış kullanıcı adı veya şifre girilirse kırmızı uyarı kutusu (`ViewBag.Error`) görünür, şifre alanı güvenlik için temizlenir ama kullanıcı adı silinmez.
   - Bilgiler doğruysa tarayıcıya güvenli bir **HttpOnly Cookie** (`KafeMenu.AdminAuth`) yazılır ve kullanıcı geldiği sayfaya (`ReturnUrl`) ya da `/Admin/Index` sayfasına yönlendirilir.
4. **Güvenli Çıkış (`/Account/Logout`):**
   - Sol menüdeki **"Çıkış Yap"** butonu bir `POST` formu olarak çalışır (CSRF korumalı).
   - Oturum çerezi silinir ve giriş ekranına `"Oturumunuz güvenli bir şekilde kapatıldı."` mesajıyla yönlendirilir.

---

## 3. Oluşturulan ve Güncellenen Dosyalar (Ne İşe Yarar?)

### A) Yeni Oluşturulan Dosyalar

#### 1. `KafeMenu/Options/AdminAccountOptions.cs`
- **Ne işe yarar?** `appsettings.json` dosyasındaki `"AdminAccount"` bölümünü C# nesnesine dönüştürür (`Username`, `Password`, `DisplayName`).
- **Neden böyle yaptık? (Options Pattern):** Kod içinde `Configuration["AdminAccount:Password"]` gibi metin (string) anahtarlarla uğraşmak yerine tip güvenli (strongly-typed) bir sınıf kullandık. Yazım hatası riskini sıfıra indirir.

#### 2. `KafeMenu/Models/LoginViewModel.cs`
- **Ne işe yarar?** Giriş formundan gelen `Username`, `Password` ve `ReturnUrl` verilerini taşır.
- **Neden böyle yaptık?** Controller metoduna tek tek `string username, string password` parametreleri almak yerine, doğrulama kurallarını (`[Required]`) üzerinde taşıyan temiz bir ViewModel kullandık.

#### 3. `KafeMenu/Services/IAdminAuthService.cs`
- **Ne işe yarar?** Kimlik doğrulama servisinin sözleşmesini (arayüzünü / interface) tanımlar:
  - `ValidateCredentials(username, password)`: Bilgilerin doğru olup olmadığını kontrol eder.
  - `CreateAdminPrincipal()`: Giriş yapan admin için kimlik bilgilerini (`ClaimsPrincipal`) üretir.
- **Neden böyle yaptık? (Dependency Inversion):** `AccountController` doğrudan somut bir sınıfa değil bu arayüze bağlıdır. İleride admin bilgilerini SQL Server veritabanından okumak isterseniz, Controller'a hiç dokunmadan sadece servisi değiştirmeniz yeterli olur.

#### 4. `KafeMenu/Services/AdminAuthService.cs`
- **Ne işe yarar?** `IAdminAuthService` arayüzünü uygular:
  - `ValidateCredentials`: Kullanıcı adı ve şifreyi `CryptographicOperations.FixedTimeEquals` ile sabit sürede karşılaştırır.
  - `CreateAdminPrincipal`: Oturum açan kullanıcıya `NameIdentifier`, `Name` ve `Role = "Admin"` bilgilerini (Claims) atar.
- **Neden böyle yaptık? (Single Responsibility):** Doğrulama ve kimlik oluşturma işi Controller'da değil, yalnızca bu işten sorumlu bir serviste durur.

---

### B) Güncellenen Mevcut Dosyalar

#### 5. `KafeMenu/appsettings.json`
- **Ne değişti?** `"AdminAccount"` yapılandırma bölümü eklendi.
- **Ne işe yarar?** Admin kullanıcı adı, şifre ve görünen adını merkezi bir ayar dosyasında tutar.

#### 6. `KafeMenu/Program.cs`
- **Ne değişti?**
  - `AdminAccountOptions` ve `IAdminAuthService` Dependency Injection (DI) konteynerine kaydedildi.
  - `AddAuthentication(...).AddCookie(...)` ile Cookie tabanlı oturum yönetimi tanımlandı (çerez adı, `HttpOnly`, `SameSite`, `LoginPath`, 8 saatlik süre ve `SlidingExpiration`).
  - Middleware hattına `app.UseAuthentication();` satırı **mutlaka `app.UseAuthorization();` öncesine** eklendi.
- **Neden sıralama önemli?** ASP.NET Core önce *"Bu kullanıcı kim?"* (`UseAuthentication`), sonra *"Bu kullanıcının buraya girmeye yetkisi var mı?"* (`UseAuthorization`) sorusunu sorar.

#### 7. `KafeMenu/Controllers/AccountController.cs`
- **Ne değişti?**
  - `[HttpGet] Login`: Giriş ekranını açar; kullanıcı zaten giriş yaptıysa direkt `/Admin`'e yönlendirir.
  - `[HttpPost] [ValidateAntiForgeryToken] Login`: Formu doğrular, `IAdminAuthService` ile kontrol eder, başarılıysa `HttpContext.SignInAsync` ile oturum açar.
  - `[HttpPost] [Authorize] [ValidateAntiForgeryToken] Logout`: `HttpContext.SignOutAsync` ile oturumu güvenli şekilde sonlandırır.
  - `[HttpGet] AccessDenied`: Yetkisiz erişim durumunda giriş ekranına yönlendirir.
- **Clean Code yaklaşımı:** Controller yalnızca HTTP akışını yönetir (istek al, servise sor, yönlendir). İç içe karmaşık `if/else` blokları yerine **erken dönüş (early return / guard clause)** kullanılmıştır.

#### 8. `KafeMenu/Controllers/AdminController.cs`
- **Ne değişti?** Sınıfın tepesine `[Authorize(Roles = "Admin")]` eklendi.
- **Ne işe yarar?** `Index`, `Create`, `Edit` ve ileride ekleyeceğiniz tüm admin aksiyonlarını tek bir satırla koruma altına alır.

#### 9. `KafeMenu/Views/Account/Login.cshtml`
- **Ne değişti?**
  - `@model KafeMenu.Models.LoginViewModel` ile strongly-typed yapıya geçirildi.
  - `<!-- TODO: ViewBag.Error alanı -->` gerçek hata ve çıkış başarı mesajlarını (`ViewBag.Error`, `TempData["SuccessMessage"]`) gösterecek şekilde tamamlandı.
  - `ReturnUrl` gizli alanı (`<input type="hidden" asp-for="ReturnUrl" />`) eklendi.
  - `asp-for` tag helper'ları sayesinde hatalı girişte kullanıcının yazdığı kullanıcı adı formda korunur ve anti-forgery token otomatik üretilir.

#### 10. `KafeMenu/Views/Shared/_AdminLayout.cshtml` & `KafeMenu/wwwroot/css/admin.css`
- **Ne değişti?**
  - Sidebar altındaki **"Çıkış Yap"** linki, güvenlik için `POST` isteği atan `<form asp-controller="Account" asp-action="Logout">` yapısına çevrildi.
  - Üst bardaki yönetici adı (`Yönetici`) ve baş harfleri (`YÖ`), oturumdaki `User.Identity.Name` bilgisinden dinamik olarak okunuyor.
  - `admin.css` içinde `.admin-nav-logout` sınıfına buton uyumluluğu (`width: 100%`, `background-color: transparent`, `border: 0`) eklendi.

#### 11. `KafeMenu/Views/Shared/_WebLayout.cshtml`
- **Ne değişti?** Vitrin üst menüsündeki buton, yönetici zaten giriş yaptıysa **"Yönetim Paneli"** (`/Admin`), yapmadıysa **"Admin Girişi"** (`/Account/Login`) gösterecek şekilde akıllı hale getirildi.

---

## 4. Uygulanan Güvenlik Önlemleri

| Güvenlik Önlemi | Ne İşe Yarar? |
| --- | --- |
| **Cookie Authentication (`HttpOnly`)** | Oturum çerezi JavaScript (`document.cookie`) ile okunamaz; XSS saldırılarına karşı korur. |
| **`[ValidateAntiForgeryToken]`** | Login ve Logout formlarında CSRF (Siteler Arası İstek Sahteciliği) saldırılarını engeller. |
| **`[Authorize(Roles = "Admin")]`** | Giriş yapmamış veya Admin rolü olmayan kullanıcıların yönetim paneline erişimini engeller. |
| **`Url.IsLocalUrl(returnUrl)`** | Giriş sonrası dış bir zararlı siteye yönlendirme (Open Redirect) saldırısını engeller. |
| **`CryptographicOperations.FixedTimeEquals`** | Şifre karşılaştırmasını sabit sürede yaparak zamanlama saldırılarını (Timing Attack) önler. |
| **`POST` ile Logout** | Çıkış işleminin basit bir link veya resim etiketiyle tetiklenmesini (Logout CSRF) engeller. |

---

## 5. Projeyi Çalıştırma ve Test Etme

Terminalde proje klasörüne girip şu komutu çalıştırabilirsiniz:

```bash
cd KafeMenu
dotnet run
```

Ardından tarayıcıda açılan adrese (örneğin `http://localhost:5257`) giderek şunları test edebilirsiniz:

1. Ana sayfayı (`/`) açıp dijital menüyü inceleyin.
2. Giriş yapmadan adres çubuğuna `/Admin` yazın -> otomatik `/Account/Login?ReturnUrl=%2FAdmin` sayfasına yönlendirildiğinizi görün.
3. Yanlış şifre girerek kırmızı hata mesajının çalıştığını doğrulayın.
4. `admin` / `123456` ile giriş yapıp Yönetim Paneli'ne (`/Admin`) geçin.
5. Sol alt köşedeki **"Çıkış Yap"** butonuna tıklayıp oturumun kapandığını ve `/Admin` sayfasının tekrar kilitlendiğini test edin.
