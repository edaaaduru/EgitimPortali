using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace EgitimPortali.Models
{
    // Migration sırasında veritabanına eklenecek başlangıç verileri
    public static class SeedData
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            var date = new DateTime(2026, 11, 1);

            // Roller (AspNetRoles)
            modelBuilder.Entity<AppRole>().HasData(
                new AppRole { Id = 1, Name = "Admin", NormalizedName = "ADMIN", Description = "Site yöneticisi, tüm yetkilere sahip", ConcurrencyStamp = "b7ad2cc0-678a-615c-33b4-7c84782ad944" },
                new AppRole { Id = 2, Name = "Egitmen", NormalizedName = "EGITMEN", Description = "Kendi kurslarını ve derslerini yönetir", ConcurrencyStamp = "edaadeae-4214-8d22-86a2-597e5f5fbedb" },
                new AppRole { Id = 3, Name = "Uye", NormalizedName = "UYE", Description = "Kurslara kayıt olur, ders izler", ConcurrencyStamp = "bb04bd64-4242-795f-8e2a-f991b2cda163" }
            );

            // Kullanıcılar (AspNetUsers) - tüm parolalar: Egitim123
            // PasswordHash, Identity'nin PasswordHasher biçimindedir (PBKDF2)
            modelBuilder.Entity<AppUser>().HasData(
                new AppUser { Id = 1, UserName = "admin", NormalizedUserName = "ADMIN", Email = "admin@egitimportali.com", NormalizedEmail = "ADMIN@EGITIMPORTALI.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAEBWQVGTsDUlgLb8I51IK6808fTDvtugf5x7tz8ACd5BWec8HldorAuJDSRudXAPr6Q==", SecurityStamp = "E3F934D45E4FAA9311998574C8713C08", ConcurrencyStamp = "89667c6b-814e-5618-63e4-ccd27e15669f", LockoutEnabled = true, AccessFailedCount = 0, PhoneNumberConfirmed = false, TwoFactorEnabled = false, FullName = "Site Yöneticisi", PhotoUrl = "no-img.png", Bio = "", IsActive = true, Created = date, Updated = date },
                new AppUser { Id = 2, UserName = "ahmet", NormalizedUserName = "AHMET", Email = "ahmet@egitimportali.com", NormalizedEmail = "AHMET@EGITIMPORTALI.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAEEWAyzy3uhzO/mRzAUDoPjAZFqDxY+U9uEbnBa8xvSR4ruKpUHYLA+Yszdl2U0vw6g==", SecurityStamp = "AA74E9679276CC73589363E42F5A7F60", ConcurrencyStamp = "8ec06e7b-19b1-b682-a230-8461ededc0eb", LockoutEnabled = true, AccessFailedCount = 0, PhoneNumberConfirmed = false, TwoFactorEnabled = false, FullName = "Ahmet Yılmaz", PhotoUrl = "no-img.png", Bio = "10 yıllık yazılım geliştirici. C#, .NET ve siber güvenlik alanlarında eğitimler veriyor.", IsActive = true, Created = date, Updated = date },
                new AppUser { Id = 3, UserName = "elif", NormalizedUserName = "ELIF", Email = "elif@egitimportali.com", NormalizedEmail = "ELIF@EGITIMPORTALI.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAED0IG3Ozoz3WwIiKFa1M5/vPwXlrsEbYyd1pfaSWRJHDpaI8xPQWSFXwmBNXAvhLeg==", SecurityStamp = "14BC59FA7ED0F0160316AEA566F0BB07", ConcurrencyStamp = "d5c0560d-bd3a-b32a-a8bc-fa67b52991d1", LockoutEnabled = true, AccessFailedCount = 0, PhoneNumberConfirmed = false, TwoFactorEnabled = false, FullName = "Elif Demir", PhotoUrl = "no-img.png", Bio = "Veri analisti ve tasarımcı. Python, UI/UX ve kişisel gelişim konularında eğitmen.", IsActive = true, Created = date, Updated = date },
                new AppUser { Id = 4, UserName = "mehmet", NormalizedUserName = "MEHMET", Email = "mehmet@egitimportali.com", NormalizedEmail = "MEHMET@EGITIMPORTALI.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAEJCPu9hUmbVgsMeDDW1nfW3iue604fG19msJ+YNFIF1zGuervS19ZTObK9OFu7d7Cw==", SecurityStamp = "C930FAC6E7AE7577EDD87F60C6E7C629", ConcurrencyStamp = "0912f474-977d-7359-9f11-543bcb4ea87b", LockoutEnabled = true, AccessFailedCount = 0, PhoneNumberConfirmed = false, TwoFactorEnabled = false, FullName = "Mehmet Kaya", PhotoUrl = "no-img.png", Bio = "", IsActive = true, Created = date, Updated = date }
            );

            // Kullanıcı - Rol eşleşmeleri (AspNetUserRoles)
            modelBuilder.Entity<IdentityUserRole<int>>().HasData(
                new IdentityUserRole<int> { UserId = 1, RoleId = 1 },
                new IdentityUserRole<int> { UserId = 2, RoleId = 2 },
                new IdentityUserRole<int> { UserId = 3, RoleId = 2 },
                new IdentityUserRole<int> { UserId = 4, RoleId = 3 }
            );

            // Kategoriler
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Yazılım Geliştirme", Description = "Programlama dilleri ve web geliştirme", Icon = "fa-code", IsActive = true, Created = date, Updated = date },
                new Category { Id = 2, Name = "Veri Bilimi", Description = "Veri analizi ve yapay zekâ", Icon = "fa-chart-bar", IsActive = true, Created = date, Updated = date },
                new Category { Id = 3, Name = "Tasarım", Description = "Grafik ve arayüz tasarımı", Icon = "fa-paint-brush", IsActive = true, Created = date, Updated = date },
                new Category { Id = 4, Name = "Siber Güvenlik", Description = "Bilgi ve ağ güvenliği", Icon = "fa-shield-alt", IsActive = true, Created = date, Updated = date },
                new Category { Id = 5, Name = "Yabancı Dil", Description = "İngilizce ve diğer diller", Icon = "fa-language", IsActive = true, Created = date, Updated = date },
                new Category { Id = 6, Name = "Kişisel Gelişim", Description = "Verimlilik ve iletişim becerileri", Icon = "fa-lightbulb", IsActive = true, Created = date, Updated = date }
            );

            // Kurslar
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "Sıfırdan C# Programlama", ShortDescription = "Değişkenlerden nesne yönelimli programlamaya kadar C# dilini adım adım öğrenin.", Description = "Bu kursta C# programlama dilinin temellerini sıfırdan öğreneceksiniz. Değişkenler, veri tipleri, koşullar, döngüler, metotlar ve nesne yönelimli programlama konularını örneklerle işliyoruz. Kurs sonunda kendi konsol uygulamalarınızı yazabilecek seviyeye geleceksiniz.", ImageUrl = "course-1.svg", Level = "Başlangıç", Price = 0, IsFeatured = true, CategoryId = 1, InstructorId = 2, IsActive = true, Created = date, Updated = date },
                new Course { Id = 2, Title = "ASP.NET Core MVC ile Web Geliştirme", ShortDescription = "Model-View-Controller mimarisiyle veritabanı destekli web uygulamaları geliştirin.", Description = "ASP.NET Core MVC ile modern web uygulamaları geliştirmeyi öğrenin. Entity Framework Core ile Code-First yaklaşımı, Repository deseni, Cookie tabanlı oturum yönetimi ve Bootstrap ile arayüz tasarımı konularını gerçek bir proje üzerinden işliyoruz.", ImageUrl = "course-2.svg", Level = "Orta", Price = 0, IsFeatured = true, CategoryId = 1, InstructorId = 2, IsActive = true, Created = date, Updated = date },
                new Course { Id = 3, Title = "Python ile Veri Analizi", ShortDescription = "Pandas ve Matplotlib ile veriyi okuyun, temizleyin ve görselleştirin.", Description = "Bu kursta Python'un veri analizi kütüphanelerini kullanarak gerçek veri setleri üzerinde çalışacağız. Veri okuma, temizleme, gruplama ve grafik çizme adımlarını uygulamalı olarak öğreneceksiniz.", ImageUrl = "course-3.svg", Level = "Başlangıç", Price = 0, IsFeatured = true, CategoryId = 2, InstructorId = 3, IsActive = true, Created = date, Updated = date },
                new Course { Id = 4, Title = "UI/UX Tasarımın Temelleri", ShortDescription = "Kullanıcı odaklı arayüz tasarımının prensiplerini ve araçlarını keşfedin.", Description = "Kullanıcı deneyimi ve arayüz tasarımının temel prensiplerini öğrenin. Renk, tipografi, hizalama, kullanıcı araştırması ve prototipleme konularını örnek projelerle işliyoruz.", ImageUrl = "course-4.svg", Level = "Başlangıç", Price = 0, IsFeatured = false, CategoryId = 3, InstructorId = 3, IsActive = true, Created = date, Updated = date },
                new Course { Id = 5, Title = "Siber Güvenliğe Giriş", ShortDescription = "Temel güvenlik kavramlarını, saldırı türlerini ve korunma yöntemlerini öğrenin.", Description = "Siber güvenliğin temel kavramlarını, yaygın saldırı türlerini ve bireysel ile kurumsal korunma yöntemlerini öğrenin. Güçlü parola, iki adımlı doğrulama, oltalama saldırıları ve ağ güvenliği konularını işliyoruz.", ImageUrl = "course-5.svg", Level = "Başlangıç", Price = 0, IsFeatured = true, CategoryId = 4, InstructorId = 2, IsActive = true, Created = date, Updated = date },
                new Course { Id = 6, Title = "Günlük İngilizce Konuşma", ShortDescription = "Günlük hayatta en çok kullanılan kalıplarla akıcı konuşmaya başlayın.", Description = "Günlük hayatta en sık karşılaşılan durumlarda kullanabileceğiniz İngilizce kalıpları öğrenin. Tanışma, alışveriş, yol tarifi ve restoran gibi konularda diyalog örnekleriyle pratik yapıyoruz.", ImageUrl = "course-6.svg", Level = "Başlangıç", Price = 0, IsFeatured = false, CategoryId = 5, InstructorId = 3, IsActive = true, Created = date, Updated = date },
                new Course { Id = 7, Title = "Etkili Zaman Yönetimi", ShortDescription = "Önceliklendirme teknikleriyle daha verimli çalışmayı öğrenin.", Description = "Zamanınızı daha verimli kullanmanızı sağlayacak teknikleri öğrenin. Önceliklendirme, Pomodoro tekniği, hedef belirleme ve erteleme alışkanlığıyla mücadele konularını işliyoruz.", ImageUrl = "course-7.svg", Level = "Başlangıç", Price = 0, IsFeatured = false, CategoryId = 6, InstructorId = 3, IsActive = true, Created = date, Updated = date }
            );

            // Dersler
            modelBuilder.Entity<Lesson>().HasData(
                new Lesson { Id = 1, CourseId = 1, OrderNo = 1, Title = "C# ve .NET'e Giriş", Content = "Bu derste C# dilinin ne olduğunu, .NET platformunu ve Visual Studio kurulumunu inceliyoruz.", VideoUrl = "", DurationMinutes = 12, IsPreview = true, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 2, CourseId = 1, OrderNo = 2, Title = "Değişkenler ve Veri Tipleri", Content = "int, string, bool, double gibi temel veri tiplerini ve değişken tanımlamayı öğreniyoruz.", VideoUrl = "", DurationMinutes = 18, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 3, CourseId = 1, OrderNo = 3, Title = "Koşullar ve Döngüler", Content = "if-else, switch, for, while ve foreach yapılarını örneklerle inceliyoruz.", VideoUrl = "", DurationMinutes = 22, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 4, CourseId = 1, OrderNo = 4, Title = "Metotlar", Content = "Metot tanımlama, parametre ve geri dönüş değerleri konularını işliyoruz.", VideoUrl = "", DurationMinutes = 20, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 5, CourseId = 1, OrderNo = 5, Title = "Sınıflar ve Nesneler", Content = "Nesne yönelimli programlamanın temeli olan sınıf ve nesne kavramlarını öğreniyoruz.", VideoUrl = "", DurationMinutes = 25, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 6, CourseId = 2, OrderNo = 1, Title = "MVC Mimarisi Nedir?", Content = "Model, View ve Controller katmanlarının görevlerini ve aralarındaki ilişkiyi inceliyoruz.", VideoUrl = "", DurationMinutes = 15, IsPreview = true, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 7, CourseId = 2, OrderNo = 2, Title = "Entity Framework Core ve Code-First", Content = "DbContext, entity sınıfları ve Migration işlemleriyle veritabanı oluşturuyoruz.", VideoUrl = "", DurationMinutes = 28, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 8, CourseId = 2, OrderNo = 3, Title = "Repository Deseni", Content = "Generic Repository yapısını kurarak veri erişimini tek noktada topluyoruz.", VideoUrl = "", DurationMinutes = 24, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 9, CourseId = 2, OrderNo = 4, Title = "Cookie ile Oturum Açma", Content = "Claims ve Cookie Authentication ile giriş ve rol bazlı yetkilendirme yapıyoruz.", VideoUrl = "", DurationMinutes = 26, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 10, CourseId = 3, OrderNo = 1, Title = "Python Kurulumu ve Jupyter", Content = "Python ve Jupyter Notebook kurulumunu yaparak ilk kodlarımızı yazıyoruz.", VideoUrl = "", DurationMinutes = 14, IsPreview = true, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 11, CourseId = 3, OrderNo = 2, Title = "Pandas ile Veri Okuma", Content = "CSV ve Excel dosyalarını DataFrame olarak okuyup inceliyoruz.", VideoUrl = "", DurationMinutes = 21, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 12, CourseId = 3, OrderNo = 3, Title = "Veri Temizleme", Content = "Eksik ve hatalı verileri tespit edip düzeltme yöntemlerini öğreniyoruz.", VideoUrl = "", DurationMinutes = 23, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 13, CourseId = 3, OrderNo = 4, Title = "Matplotlib ile Görselleştirme", Content = "Çizgi, sütun ve pasta grafikleriyle verileri görselleştiriyoruz.", VideoUrl = "", DurationMinutes = 19, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 14, CourseId = 4, OrderNo = 1, Title = "UI ve UX Arasındaki Fark", Content = "Arayüz tasarımı ile kullanıcı deneyimi kavramlarını karşılaştırıyoruz.", VideoUrl = "", DurationMinutes = 10, IsPreview = true, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 15, CourseId = 4, OrderNo = 2, Title = "Renk ve Tipografi", Content = "Doğru renk paleti ve yazı tipi seçiminin önemini inceliyoruz.", VideoUrl = "", DurationMinutes = 17, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 16, CourseId = 4, OrderNo = 3, Title = "Wireframe ve Prototip", Content = "Fikirlerimizi taslak ve prototiplere dönüştürmeyi öğreniyoruz.", VideoUrl = "", DurationMinutes = 20, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 17, CourseId = 5, OrderNo = 1, Title = "Siber Güvenlik Nedir?", Content = "Gizlilik, bütünlük ve erişilebilirlik ilkelerini öğreniyoruz.", VideoUrl = "", DurationMinutes = 13, IsPreview = true, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 18, CourseId = 5, OrderNo = 2, Title = "Yaygın Saldırı Türleri", Content = "Oltalama, zararlı yazılım ve parola saldırılarını inceliyoruz.", VideoUrl = "", DurationMinutes = 19, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 19, CourseId = 5, OrderNo = 3, Title = "Korunma Yöntemleri", Content = "Güçlü parola, güncelleme ve yedekleme alışkanlıklarını ele alıyoruz.", VideoUrl = "", DurationMinutes = 16, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 20, CourseId = 6, OrderNo = 1, Title = "Tanışma ve Selamlaşma", Content = "Kendini tanıtma ve selamlaşma kalıplarını öğreniyoruz.", VideoUrl = "", DurationMinutes = 11, IsPreview = true, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 21, CourseId = 6, OrderNo = 2, Title = "Alışveriş Diyalogları", Content = "Mağazada ve markette kullanılan ifadeleri pratik ediyoruz.", VideoUrl = "", DurationMinutes = 15, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 22, CourseId = 6, OrderNo = 3, Title = "Yol Tarifi Sorma", Content = "Yön sorma ve tarif etme kalıplarını öğreniyoruz.", VideoUrl = "", DurationMinutes = 14, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 23, CourseId = 7, OrderNo = 1, Title = "Zaman Yönetiminin Önemi", Content = "Zamanı verimli kullanmanın iş ve okul hayatına etkilerini inceliyoruz.", VideoUrl = "", DurationMinutes = 9, IsPreview = true, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 24, CourseId = 7, OrderNo = 2, Title = "Önceliklendirme Teknikleri", Content = "Eisenhower matrisi ile işleri önem ve aciliyete göre sıralıyoruz.", VideoUrl = "", DurationMinutes = 16, IsPreview = false, IsActive = true, Created = date, Updated = date },
                new Lesson { Id = 25, CourseId = 7, OrderNo = 3, Title = "Pomodoro Tekniği", Content = "25 dakikalık odaklanma döngüleriyle verimli çalışmayı öğreniyoruz.", VideoUrl = "", DurationMinutes = 12, IsPreview = false, IsActive = true, Created = date, Updated = date }
            );

            // Örnek kayıtlar ve ilerleme (Mehmet Kaya)
            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment { Id = 1, UserId = 4, CourseId = 1, IsCompleted = false, IsActive = true, Created = date, Updated = date },
                new Enrollment { Id = 2, UserId = 4, CourseId = 3, IsCompleted = false, IsActive = true, Created = date, Updated = date }
            );
            modelBuilder.Entity<LessonProgress>().HasData(
                new LessonProgress { Id = 1, UserId = 4, LessonId = 1, IsActive = true, Created = date, Updated = date },
                new LessonProgress { Id = 2, UserId = 4, LessonId = 2, IsActive = true, Created = date, Updated = date },
                new LessonProgress { Id = 3, UserId = 4, LessonId = 10, IsActive = true, Created = date, Updated = date }
            );

            // Yorumlar (IsActive = onaylı)
            modelBuilder.Entity<Review>().HasData(
                new Review { Id = 1, UserId = 4, CourseId = 1, Rating = 5, Comment = "Anlatım çok açık ve anlaşılır, yeni başlayanlar için harika bir kurs.", IsActive = true, Created = date, Updated = date },
                new Review { Id = 2, UserId = 4, CourseId = 3, Rating = 4, Comment = "Örnekler çok faydalı, biraz daha uzun olabilirdi.", IsActive = true, Created = date, Updated = date },
                new Review { Id = 3, UserId = 3, CourseId = 1, Rating = 4, Comment = "Konular güzel sıralanmış, tavsiye ederim.", IsActive = false, Created = date, Updated = date }
            );

            // Duyurular
            modelBuilder.Entity<Announcement>().HasData(
                new Announcement { Id = 1, Title = "Eğitim Portalımız Yayında!", Content = "Tüm eğitimlerimize ücretsiz kayıt olabilir, tamamladığınız kurslar için sertifika alabilirsiniz.", IsActive = true, Created = date, Updated = date },
                new Announcement { Id = 2, Title = "Yeni Kurslar Eklendi", Content = "Siber Güvenlik ve Veri Bilimi kategorilerine yeni kurslar eklendi.", IsActive = true, Created = date, Updated = date }
            );
        }
    }
}
