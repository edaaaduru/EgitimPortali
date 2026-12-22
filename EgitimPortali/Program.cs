using System.Reflection;
using AspNetCoreHero.ToastNotification;
using AspNetCoreHero.ToastNotification.Extensions;
using EgitimPortali.Helpers;
using EgitimPortali.Hubs;
using EgitimPortali.Localisation;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Veritabanı (Code-First, SQL Server)
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("sqlCon"));
    opt.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
});

// Repository'ler
builder.Services.AddScoped(typeof(GenericRepository<>));
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<CourseRepository>();
builder.Services.AddScoped<LessonRepository>();
builder.Services.AddScoped<EnrollmentRepository>();
builder.Services.AddScoped<LessonProgressRepository>();
builder.Services.AddScoped<ReviewRepository>();
builder.Services.AddScoped<AnnouncementRepository>();
builder.Services.AddScoped<ContactMessageRepository>();

// AutoMapper
builder.Services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());

// Bildirimler (Toast)
builder.Services.AddNotyf(config =>
{
    config.DurationInSeconds = 5;
    config.IsDismissable = true;
    config.Position = NotyfPosition.BottomRight;
});

// ASP.NET Identity üyelik sistemi
builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
    // Kullanıcı ayarları
    options.User.RequireUniqueEmail = true;

    // Parola kuralları
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;

    // 3 hatalı girişte hesap 3 dakika kilitlenir
    options.Lockout.MaxFailedAccessAttempts = 3;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3);
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<AppDbContext>()          // Kullanıcı ve rolleri AppDbContext'te sakla
.AddDefaultTokenProviders()                        // Parola sıfırlama anahtarları için
.AddErrorDescriber<ErrorDescription>()             // Türkçe hata mesajları
.AddClaimsPrincipalFactory<AppClaimsFactory>();    // Cookie'ye Ad Soyad ve Fotoğraf ekler

// Identity'nin Cookie (oturum) ayarları
builder.Services.ConfigureApplicationCookie(opt =>
{
    opt.Cookie.Name = "EgitimPortaliAuth";
    opt.Cookie.HttpOnly = true;
    opt.ExpireTimeSpan = TimeSpan.FromDays(3);
    opt.SlidingExpiration = true;
    opt.LoginPath = "/Home/Login";
    opt.LogoutPath = "/Home/Logout";
    opt.AccessDeniedPath = "/Home/AccessDenied";
});

// SignalR (yönetim paneli anlık bildirimleri)
builder.Services.AddSignalR();

// Dosya yükleme (profil ve kurs görselleri)
builder.Services.AddSingleton<IFileProvider>(new PhysicalFileProvider(Directory.GetCurrentDirectory()));

var app = builder.Build();

// Uygulama açılırken bekleyen Migration'ları uygula (veritabanı yoksa oluşturur)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseNotyf();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// SignalR Hub adresi: yönetim paneli bu adrese bağlanır
app.MapHub<AdminHub>("/admin-hub");

app.Run();
