# Aroma Bistro — Dijital Menü & Yönetim Paneli (KafeMenu)

Modern kafe ve restoranlar için geliştirilmiş **QR / Dijital Menü Vitrini** ve **Yönetim Paneli** uygulamasıdır.  
**ASP.NET Core MVC (.NET 10)**, **Entity Framework Core** ve **Microsoft SQL Server** kullanılarak katmanlı, sürdürülebilir ve **Clean Code** prensiplerine uygun bir mimariyle geliştirilmiştir.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=flat-square)
![EF Core](https://img.shields.io/badge/Entity%20Framework%20Core-SQL%20Server-CC2927?style=flat-square&logo=microsoftsqlserver)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=flat-square&logo=bootstrap)

---

## Ekran Görüntüleri

| Dijital Menü Vitrini (`/`) | Admin Yönetim Paneli (`/Admin`) |
| :---: | :---: |
| ![Dijital Menü Vitrini](docs/screenshots/vitrin.png) | ![Admin Yönetim Paneli](docs/screenshots/admin-panel.png) |

---

## Öne Çıkan Özellikler

### Müşteri Vitrini (`/`)
- **Kategoriye Göre Canlı Filtreleme:** *Tümü*, *Başlangıç*, *Ana Yemek*, *İçecek* ve *Tatlı* kategorileri arasında sayfa yenilenmeden anlık filtreleme.
- **Responsive Tasarım:** Masaüstü, tablet ve mobil (QR kod üzerinden erişim) cihazlarla tam uyumlu arayüz.
- **Dinamik Veri:** Tüm ürünler SQL Server veritabanından okunur; yönetim panelinden yapılan değişiklikler anında vitrine yansır.

### Yönetim Paneli (`/Admin`)
- **Dashboard & İstatistikler:** Toplam ürün sayısı, aktif kategori sayısı ve ortalama fiyat özeti.
- **Tam CRUD İşlemleri:** Ürün ekleme, düzenleme, silme ve tablo içi anlık arama.
- **Görsel Yönetimi:** Yeni ürün fotoğrafı yükleme, anlık önizleme, eski görseli değiştirme/geri alma ve kategoriye özel varsayılan görsel atama.
- **Otomatik Seed Data:** Veritabanı ilk kez oluşturulduğunda tablo boşsa 4 örnek ürün otomatik olarak eklenir.

### Güvenlik & Kimlik Doğrulama (`/Account/Login`)
- **Cookie Authentication:** `HttpOnly` ve `SameSite=Lax` korumalı oturum çerezleri, 8 saatlik kayan oturum süresi (*Sliding Expiration*).
- **Yetkilendirme:** Tüm yönetim paneli uç noktaları `[Authorize(Roles = "Admin")]` ile korunur.
- **Güvenlik Önlemleri:** Formlarda `[ValidateAntiForgeryToken]` (CSRF koruması), `Url.IsLocalUrl` (Open Redirect koruması) ve sabit süreli şifre karşılaştırması (`CryptographicOperations.FixedTimeEquals`).

---

## Mimari ve Clean Code Yaklaşımı

Projede iş mantığını Controller katmanından ayırmak ve test edilebilir/genişletilebilir bir yapı kurmak için aşağıdaki tasarım desenleri uygulanmıştır:

- **Repository Pattern (`IProductRepository` → `SqlProductRepository`):** Veri erişim katmanı soyutlanmıştır. Controller'lar doğrudan `DbContext` ile değil arayüz üzerinden konuşur.
- **Service Abstraction (`IAdminAuthService`, `IImageStorageService`):** Kimlik doğrulama ve dosya depolama sorumlulukları tek amaçlı servislere bölünmüştür (*Single Responsibility Principle*).
- **Options Pattern (`AdminAccountOptions`):** Yönetici hesap bilgileri kod içine gömülmek yerine `appsettings.json` üzerinden tip güvenli (*strongly-typed*) olarak okunur.
- **ViewModel & Data Annotations (`LoginViewModel`, `ProductFormViewModel`, `AdminDashboardViewModel`):** Form doğrulamaları ve ekran verileri domain modellerinden ayrılmıştır.

---

## Kullanılan Teknolojiler

- **Backend:** C#, ASP.NET Core MVC (.NET 10)
- **Veritabanı & ORM:** Microsoft SQL Server (Express), Entity Framework Core (`SqlServer`, `Design`)
- **Kimlik Doğrulama:** ASP.NET Core Cookie Authentication
- **Frontend:** Razor Views, HTML5, CSS3, JavaScript (Vanilla), Bootstrap 5.3, Font Awesome 6, Bootstrap Icons

---

## Proje Yapısı

```text
├── KafeMenu/
│   ├── Controllers/          # HomeController, AdminController, AccountController
│   ├── Data/                 # AppDbContext (EF Core) ve DbInitializer (Seed Data)
│   ├── Migrations/           # Entity Framework Core veritabanı migration dosyaları
│   ├── Models/               # Product, LoginViewModel, ProductFormViewModel, AdminDashboardViewModel
│   ├── Options/              # AdminAccountOptions (Options Pattern)
│   ├── Services/             # IProductRepository, SqlProductRepository, IAdminAuthService, IImageStorageService
│   ├── Views/                # Vitrin (Home), Yönetim Paneli (Admin), Giriş (Account) ve Shared Layout'lar
│   ├── wwwroot/              # Statik dosyalar (CSS, JS, yüklenen ürün görselleri)
│   ├── appsettings.json      # Veritabanı bağlantı cümlesi ve admin hesap ayarları
│   └── Program.cs            # DI kayıtları, Authentication & Middleware pipeline
└── ADMIN_GIRIS_DOKUMANTASYONU.md
```

---

## Kurulum ve Çalıştırma

### Gereksinimler
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express veya Developer sürümü)

### Adımlar

1. **Projeyi klonlayın:**
   ```bash
   git clone https://github.com/Muhammet-dg/dijital-menu
   cd KafeMenu/KafeMenu
   ```

2. **Veritabanı bağlantı ayarını kontrol edin:**
   `KafeMenu/appsettings.json` dosyasındaki `DefaultConnection` alanını kendi SQL Server instance adınıza göre güncelleyin (varsayılan olarak `.\SQLEXPRESS` ayarlıdır):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.\\SQLEXPRESS;Database=KafeMenuDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

3. **Veritabanını oluşturun (Migration):**
   ```bash
   dotnet ef database update
   ```
   *(Not: `dotnet-ef` aracı kurulu değilse `dotnet tool install --global dotnet-ef` komutuyla kurabilirsiniz.)*

4. **Uygulamayı başlatın:**
   ```bash
   dotnet run
   ```
   Tarayıcıdan konsolda belirtilen adrese (ör. `http://localhost:5257`) giderek dijital menüyü görüntüleyebilirsiniz.

### Varsayılan Admin Giriş Bilgileri
- **Giriş Adresi:** `/Account/Login`
- **Kullanıcı Adı:** `admin`
- **Şifre:** `123456`

> Güvenlik notu: Canlı ortama almadan önce `appsettings.json` içindeki `AdminAccount` bilgilerini ve bağlantı ayarlarını User Secrets veya ortam değişkenleri (Environment Variables) üzerinden yönetmeniz önerilir.
