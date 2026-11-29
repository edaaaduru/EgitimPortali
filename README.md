# EğitimPortalı

ASP.NET Core MVC (.NET 9) ile geliştirilmiş online eğitim portalı. Genel (öğrenci) arayüzü ve yönetim paneli olmak üzere iki ayrı arayüzü vardır.

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Altyapı | ASP.NET Core MVC, .NET 9 |
| Veritabanı | SQL Server, Entity Framework Core 9 (Code-First) |
| Veri erişimi | Generic Repository deseni |
| Oturum / Yetki | Cookie Authentication, Claims, rol bazlı yetkilendirme (Admin, Egitmen, Uye) |
| Parola | MD5 + Salt (NETCore.Encrypt) |
| Eşleme | AutoMapper (Entity ↔ ViewModel) |
| Bildirim | AspNetCoreHero.ToastNotification (Notyf) |
| Genel arayüz | Bootstrap 5, Font Awesome, Poppins yazı tipi |
| Yönetim paneli | SB Admin 2 (Bootstrap 4), Chart.js |
| AJAX | jQuery `$.ajax` / `$.post` |

## Kurulum

1. `EgitimPortali.sln` dosyasını Visual Studio 2022 ile açın.
2. `EgitimPortali/appsettings.json` içindeki `sqlCon` bağlantı cümlesini kendi SQL Server'ınıza göre düzenleyin.
   - Windows Authentication: `Data Source=.;Initial Catalog=EgitimPortaliDB;Integrated Security=True;TrustServerCertificate=True`
   - SQL kullanıcısı: `Data Source=.;Initial Catalog=EgitimPortaliDB;User Id=sa;Password=SIFRE;TrustServerCertificate=True`
   - SQL Express kullanıyorsanız `Data Source=.\SQLEXPRESS` yazın.
3. **Araçlar > NuGet Paket Yöneticisi > Paket Yöneticisi Konsolu**'nu açıp sırasıyla çalıştırın:
   ```
   Add-Migration Initial
   Update-Database
   ```
4. Projeyi çalıştırın (F5).

## Hazır Kullanıcılar (parola: `123456`)

| Kullanıcı adı | Rol | Açıklama |
|---|---|---|
| `admin` | Admin | Tüm yönetim paneli |
| `ahmet` | Egitmen | Kendi kurslarını ve derslerini yönetir |
| `elif` | Egitmen | Kendi kurslarını ve derslerini yönetir |
| `mehmet` | Uye | 2 kursa kayıtlı, ilerleme ve yorum örneği |

## Özellikler

### Genel arayüz
- Ana sayfa: arama, istatistikler, kategoriler, öne çıkan kurslar, duyurular
- Kurs kataloğu: kategori, seviye ve metin ile filtreleme, sayfalama
- Kurs detayı: müfredat, eğitmen kartı, puan dağılımı, onaylı yorumlar
- Önizleme dersleri (kayıt olmadan izlenebilir)
- **Kursa kayıt (AJAX)**
- Ders izleme: YouTube videosu veya metin ders, önceki/sonraki ders
- **Dersi tamamlandı olarak işaretleme ve ilerleme çubuğu (AJAX)**
- Kurslarım sayfası ve ilerleme yüzdeleri
- Tüm dersler bitince yazdırılabilir tamamlama sertifikası
- Kursa yorum ve puan verme (yönetici onaylı)
- Eğitmen profil sayfası
- Üye ol (fotoğraf yükleme), giriş, çıkış, profil düzenleme, parola değiştirme
- Hakkımızda ve iletişim formu

### Yönetim paneli
- Dashboard: özet kartlar, aylık kayıt grafiği, kategori grafiği, son kayıtlar, popüler kurslar
- Kategori yönetimi (CRUD)
- Kurs yönetimi (CRUD, görsel yükleme). Eğitmen sadece kendi kurslarını görür
- Ders yönetimi (CRUD, YouTube bağlantısı, sıra, süre, önizleme)
- Kullanıcı yönetimi ve rol atama (sistemde en az bir yönetici kalma kuralı)
- **Yorum onaylama ve silme (AJAX)**
- Duyuru yönetimi (CRUD)
- İletişim mesajları (okundu takibi)

## Proje Yapısı

```
EgitimPortali/
├── Controllers/     Genel: Home, Catalog, Learn, Profile
│                    Yönetim: Admin, Category, Course, Lesson, User, Review, Announcement, Message
├── Helpers/         Parola, oturum, dosya yükleme, video ve yıldız yardımcıları
├── Mapping/         AutoMapper profili
├── Models/          Entity sınıfları, AppDbContext, SeedData
├── Repositories/    GenericRepository ve tablo repository'leri
├── ViewModels/      Form ve sayfa modelleri
├── Views/           Shared/_Layout (genel), Shared/_LayoutAdmin (yönetim)
└── wwwroot/         css, js, kütüphaneler, SB Admin 2, yüklenen görseller
```

## Veritabanı Tabloları

`Users`, `Categories`, `Courses`, `Lessons`, `Enrollments`, `LessonProgresses`, `Reviews`, `Announcements`, `ContactMessages`

Tüm tablolarda ortak `Id`, `IsActive`, `Created`, `Updated` alanları bulunur (`BaseEntity`).
