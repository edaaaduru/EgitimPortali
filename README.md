# EğitimPortalı

ASP.NET Core MVC (.NET 9) ile geliştirilmiş online eğitim portalı. Genel (öğrenci) arayüzü ve yönetim paneli olmak üzere iki ayrı arayüzü vardır.

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Altyapı | ASP.NET Core MVC, .NET 9 |
| Veritabanı | SQL Server, Entity Framework Core 9 (Code-First) |
| Veri erişimi | Generic Repository deseni |
| Üyelik | ASP.NET Core Identity (UserManager, SignInManager, RoleManager), Cookie ile oturum |
| Yetki | Rol bazlı yetkilendirme (Admin, Egitmen, Uye) ve panelden rol yönetimi |
| Anlık bildirim | SignalR (yönetim paneli canlı bildirimleri) |
| Parola | Identity PasswordHasher (PBKDF2), 3 hatalı girişte hesap kilitleme |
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
3. Projeyi çalıştırın (F5). Veritabanı ilk açılışta Migration ile otomatik oluşturulur (`Database.Migrate()`).

## Hazır Kullanıcılar (parola: `Egitim123`)

| Kullanıcı adı | Rol | Açıklama |
|---|---|---|
| `admin` | Admin | Tüm yönetim paneli |
| `ahmet` | Egitmen | Kendi kurslarını ve derslerini yönetir |
| `elif` | Egitmen | Kendi kurslarını ve derslerini yönetir |
| `mehmet` | Uye | 2 kursa kayıtlı, ilerleme ve yorum örneği |

Ayrıca 10 örnek öğrenci vardır (`ayse.celik`, `burak.sahin`, `zeynep.arslan`, `emre.ozturk`, `selin.aydin`, `can.yildiz`, `merve.koc`, `oguz.polat`, `deniz.kurt`, `ece.sen`; parola yine `Egitim123`). Her kursu farklı öğrenciler almıştır; bazıları kursu tamamlamış, bazıları devam etmektedir ve kurslara yorum yapmışlardır. Bu veriler ikinci migration (`OrnekOgrenciler`) ile eklenir.

## Özellikler

### Genel arayüz
- Ana sayfa: arama, istatistikler, kategoriler, öne çıkan kurslar, duyurular
- Kurs kataloğu: kategori, seviye ve metin ile filtreleme, sayfalama
- Kurs detayı: müfredat, eğitmen kartı, puan dağılımı, onaylı yorumlar
- **Bu Kursu Alanlar** listesi: kursa kayıtlı öğrenciler, kayıt tarihi, ilerleme yüzdesi / tamamladı rozeti; yorumlarda "Kursu tamamladı / Kursu alıyor" etiketi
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
- Kursu alan öğrenciler sayfası: her öğrencinin ilerlemesi, puanı ve yorumu (onay durumu ile)
- Ders yönetimi (CRUD, YouTube bağlantısı, sıra, süre, önizleme)
- Kullanıcı yönetimi (Identity), parola sıfırlama, kilitli hesabın kilidini açma
- **Rol (yetki) yönetimi**: rol ekleme/düzenleme/silme, kullanıcılara birden fazla rol atama (sistemde en az bir yönetici kalma kuralı)
- **SignalR canlı bildirimler**: yeni üye, kurs kaydı, kurs tamamlama, yorum, mesaj ve kategori değişiklikleri panelde sayfa yenilenmeden görünür; Dashboard sayaçları anlık güncellenir
- **Yorum onaylama ve silme (AJAX)**
- Duyuru yönetimi (CRUD)
- İletişim mesajları (okundu takibi)

## Proje Yapısı

```
EgitimPortali/
├── Controllers/     Genel: Home, Catalog, Learn, Profile
│                    Yönetim: Admin, Category, Course, Lesson, User, Role, Review, Announcement, Message
├── Helpers/         Oturum (Claim), dosya yükleme, video ve yıldız yardımcıları
├── Hubs/            SignalR AdminHub
├── Localisation/    Identity hata mesajlarının Türkçesi
├── Mapping/         AutoMapper profili
├── Migrations/      Initial ve OrnekOgrenciler migration'ları
├── Models/          Entity sınıfları, AppDbContext, SeedData, SeedStudents
├── Repositories/    GenericRepository ve tablo repository'leri
├── ViewModels/      Form ve sayfa modelleri
├── Views/           Shared/_Layout (genel), Shared/_LayoutAdmin (yönetim)
└── wwwroot/         css, js, kütüphaneler, SB Admin 2, yüklenen görseller
```

## Veritabanı Tabloları

`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles` (ve diğer Identity tabloları), `Categories`, `Courses`, `Lessons`, `Enrollments`, `LessonProgresses`, `Reviews`, `Announcements`, `ContactMessages`

Tüm tablolarda ortak `Id`, `IsActive`, `Created`, `Updated` alanları bulunur (`BaseEntity`).
