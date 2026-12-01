using System.Globalization;
using KafeMenu.Data;
using KafeMenu.Options;
using KafeMenu.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Formlardan gelen ondalıklı sayıların (örn. 145.50) işletim sistemi dilinden bağımsız doğru okunması için
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

// MVC servislerini ekle
builder.Services.AddControllersWithViews();

// SQL Server (Entity Framework Core) bağlantısı
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Admin hesap ayarlarını Options Pattern ile bağla ve servisleri DI konteynerine kaydet
builder.Services.Configure<AdminAccountOptions>(
    builder.Configuration.GetSection(AdminAccountOptions.SectionName));
builder.Services.AddScoped<IAdminAuthService, AdminAuthService>();
builder.Services.AddScoped<IProductRepository, SqlProductRepository>();
builder.Services.AddScoped<IImageStorageService, LocalImageStorageService>();

// Cookie tabanlı kimlik doğrulama yapılandırması
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "KafeMenu.AdminAuth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// Veritabanı tablolarını hazırla ve boşsa örnek ürünleri ekle
await DbInitializer.SeedIfEmptyAsync(app.Services);

// HTTP istek hattını (middleware pipeline) yapılandır
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
// Çalışma zamanında wwwroot/uploads altına yüklenen ürün fotoğraflarını sunabilmek için gerekli
app.UseStaticFiles();
app.UseRouting();

// Sıralama kritik: Önce kimlik doğrulama (Authentication), sonra yetkilendirme (Authorization)
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
