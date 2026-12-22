using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace EgitimPortali.Models
{
    // 2. migration (OrnekOgrenciler) ile eklenen örnek öğrenciler, kurs kayıtları, ilerlemeler ve yorumlar.
    // Böylece her kursun detay sayfasında farklı öğrenciler ve yorumlar görünür.
    public static class SeedStudents
    {
        public static void SeedSampleStudents(this ModelBuilder modelBuilder)
        {
            // Öğrenci hesapları (hepsinin parolası: Egitim123)
            modelBuilder.Entity<AppUser>().HasData(
                new AppUser { Id = 101, UserName = "ayse.celik", NormalizedUserName = "AYSE.CELIK", Email = "ayse.celik@mail.com", NormalizedEmail = "AYSE.CELIK@MAIL.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAEBl6F6nHi1DBb4LiBu4bNKq/TwMD/Ky0yVVPIkGP/Vt7Nz9fLhbOERYj/eVuB1eJnA==", SecurityStamp = "4DAD2986CE8349606A06E9AB85A0BCC1", ConcurrencyStamp = "2cb85f3f-4a24-e39a-5d99-8017f5e2fc57", LockoutEnabled = true, AccessFailedCount = 0, PhoneNumberConfirmed = false, TwoFactorEnabled = false, FullName = "Ayşe Çelik", PhotoUrl = "no-img.png", Bio = "", IsActive = true, Created = new DateTime(2026, 11, 2), Updated = new DateTime(2026, 11, 2) },
                new AppUser { Id = 102, UserName = "burak.sahin", NormalizedUserName = "BURAK.SAHIN", Email = "burak.sahin@mail.com", NormalizedEmail = "BURAK.SAHIN@MAIL.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAEN7r4RWzL4uhdJ6RS1bv4cDBx26IPcMbiS2jLphHHTZRswFT/WzVwNBWHYLXwRZO3A==", SecurityStamp = "8A4996EFB447C0CEB48438B5C41F9DFD", ConcurrencyStamp = "eae0d2c1-1c33-9464-473d-212ba950666d", LockoutEnabled = true, AccessFailedCount = 0, PhoneNumberConfirmed = false, TwoFactorEnabled = false, FullName = "Burak Şahin", PhotoUrl = "no-img.png", Bio = "", IsActive = true, Created = new DateTime(2026, 11, 2), Updated = new DateTime(2026, 11, 2) },
                new AppUser { Id = 103, UserName = "zeynep.arslan", NormalizedUserName = "ZEYNEP.ARSLAN", Email = "zeynep.arslan@mail.com", NormalizedEmail = "ZEYNEP.ARSLAN@MAIL.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAEEYD0m4pUW6ucIwuqZaTzhbmrZOO+zqKUV3L0nqZ8xjkh0q3NylzBbXxkvGq5tn2ZA==", SecurityStamp = "D0B0090D625909923FB81D2706E55426", ConcurrencyStamp = "dc159e6a-409c-38f2-6b68-b48ebf13c171", LockoutEnabled = true, AccessFailedCount = 0, PhoneNumberConfirmed = false, TwoFactorEnabled = false, FullName = "Zeynep Arslan", PhotoUrl = "no-img.png", Bio = "", IsActive = true, Created = new DateTime(2026, 11, 2), Updated = new DateTime(2026, 11, 2) },
                new AppUser { Id = 104, UserName = "emre.ozturk", NormalizedUserName = "EMRE.OZTURK", Email = "emre.ozturk@mail.com", NormalizedEmail = "EMRE.OZTURK@MAIL.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAEIf/Ij44wVWvN5wiwY5TjCImFiuA0FnPL0n0B93K0slK/eITMdGuomZul7veHuTy1g==", SecurityStamp = "A3F96F0E51436D1FCD68615C80690847", ConcurrencyStamp = "b969ec07-f1f8-3a79-af37-1d87d8a8f065", LockoutEnabled = true, AccessFailedCount = 0, PhoneNumberConfirmed = false, TwoFactorEnabled = false, FullName = "Emre Öztürk", PhotoUrl = "no-img.png", Bio = "", IsActive = true, Created = new DateTime(2026, 11, 2), Updated = new DateTime(2026, 11, 2) },
                new AppUser { Id = 105, UserName = "selin.aydin", NormalizedUserName = "SELIN.AYDIN", Email = "selin.aydin@mail.com", NormalizedEmail = "SELIN.AYDIN@MAIL.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAECHXGE8SqqGoLcaCBEseWYt8ocpWJx1aNlF/Ty/dRv0ZjCVpBY0JBbEDvflxLTHF0Q==", SecurityStamp = "8D1A6BFFFF9A39142335E9E266CEA9FA", ConcurrencyStamp = "caa7e9bf-d007-24a1-23cf-493f0febddf8", LockoutEnabled = true, AccessFailedCount = 0, PhoneNumberConfirmed = false, TwoFactorEnabled = false, FullName = "Selin Aydın", PhotoUrl = "no-img.png", Bio = "", IsActive = true, Created = new DateTime(2026, 11, 2), Updated = new DateTime(2026, 11, 2) },
                new AppUser { Id = 106, UserName = "can.yildiz", NormalizedUserName = "CAN.YILDIZ", Email = "can.yildiz@mail.com", NormalizedEmail = "CAN.YILDIZ@MAIL.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAEBeYx5k2DE7z1T5gzGWD5Osvo77u2L6vsVwOTkJmQOhwCR+P2bOxaWGmzv6MwJm50Q==", SecurityStamp = "E1FF83AB26A2658F32521553E014BE00", ConcurrencyStamp = "cd425ec3-8f13-8999-8869-510db4a02517", LockoutEnabled = true, AccessFailedCount = 0, PhoneNumberConfirmed = false, TwoFactorEnabled = false, FullName = "Can Yıldız", PhotoUrl = "no-img.png", Bio = "", IsActive = true, Created = new DateTime(2026, 11, 2), Updated = new DateTime(2026, 11, 2) },
                new AppUser { Id = 107, UserName = "merve.koc", NormalizedUserName = "MERVE.KOC", Email = "merve.koc@mail.com", NormalizedEmail = "MERVE.KOC@MAIL.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAEA83wCst1017XQS/6LyCuD5YmhbCsssp1YUTTyEJo/ikOUHuesHELhUknpDI2U7Qvg==", SecurityStamp = "54BEC7D835C33744AF929A91F4873115", ConcurrencyStamp = "b730d88f-e1e8-a4aa-1f9d-b8dd8a3b09dd", LockoutEnabled = true, AccessFailedCount = 0, PhoneNumberConfirmed = false, TwoFactorEnabled = false, FullName = "Merve Koç", PhotoUrl = "no-img.png", Bio = "", IsActive = true, Created = new DateTime(2026, 11, 2), Updated = new DateTime(2026, 11, 2) },
                new AppUser { Id = 108, UserName = "oguz.polat", NormalizedUserName = "OGUZ.POLAT", Email = "oguz.polat@mail.com", NormalizedEmail = "OGUZ.POLAT@MAIL.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAEL9qk/20uerO/6X3qo1Q0t4EZU4ausWlgCqUwylQQIjZkxqjdWawKLzI4SNSiyjLRw==", SecurityStamp = "68E06B0C4F27B35C11B5AECDA386A3A0", ConcurrencyStamp = "dbd5f6d2-f095-29af-81dd-a9da14f50791", LockoutEnabled = true, AccessFailedCount = 0, PhoneNumberConfirmed = false, TwoFactorEnabled = false, FullName = "Oğuz Polat", PhotoUrl = "no-img.png", Bio = "", IsActive = true, Created = new DateTime(2026, 11, 2), Updated = new DateTime(2026, 11, 2) },
                new AppUser { Id = 109, UserName = "deniz.kurt", NormalizedUserName = "DENIZ.KURT", Email = "deniz.kurt@mail.com", NormalizedEmail = "DENIZ.KURT@MAIL.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAEJuSiL27AiRpHMBj/SkqS3kOGPR/Qt2LEkYNV1toSypIC1JkE+FbVrctAulVul7s0A==", SecurityStamp = "9995D8AAFF0F3B81A3E2889C795E846B", ConcurrencyStamp = "689edcd6-cfec-9e2c-aebf-999324405d96", LockoutEnabled = true, AccessFailedCount = 0, PhoneNumberConfirmed = false, TwoFactorEnabled = false, FullName = "Deniz Kurt", PhotoUrl = "no-img.png", Bio = "", IsActive = true, Created = new DateTime(2026, 11, 2), Updated = new DateTime(2026, 11, 2) },
                new AppUser { Id = 110, UserName = "ece.sen", NormalizedUserName = "ECE.SEN", Email = "ece.sen@mail.com", NormalizedEmail = "ECE.SEN@MAIL.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAEDEsv8nw3NTEqlJs+OUTfxSn9U7NiHD+lQkw8cqwzFnMzhc9m/8KyhWWZ104ro/8ew==", SecurityStamp = "561D2417EB837BA8818DCED3D0398C72", ConcurrencyStamp = "925b1ec9-5f48-07bc-6eca-ce3c0490ca26", LockoutEnabled = true, AccessFailedCount = 0, PhoneNumberConfirmed = false, TwoFactorEnabled = false, FullName = "Ece Şen", PhotoUrl = "no-img.png", Bio = "", IsActive = true, Created = new DateTime(2026, 11, 2), Updated = new DateTime(2026, 11, 2) }
            );

            // Hepsi "Uye" rolünde
            modelBuilder.Entity<IdentityUserRole<int>>().HasData(
                new IdentityUserRole<int> { UserId = 101, RoleId = 3 },
                new IdentityUserRole<int> { UserId = 102, RoleId = 3 },
                new IdentityUserRole<int> { UserId = 103, RoleId = 3 },
                new IdentityUserRole<int> { UserId = 104, RoleId = 3 },
                new IdentityUserRole<int> { UserId = 105, RoleId = 3 },
                new IdentityUserRole<int> { UserId = 106, RoleId = 3 },
                new IdentityUserRole<int> { UserId = 107, RoleId = 3 },
                new IdentityUserRole<int> { UserId = 108, RoleId = 3 },
                new IdentityUserRole<int> { UserId = 109, RoleId = 3 },
                new IdentityUserRole<int> { UserId = 110, RoleId = 3 }
            );

            // Her kursu farklı öğrenciler alıyor
            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment { Id = 101, UserId = 101, CourseId = 1, IsCompleted = true, CompletedDate = new DateTime(2026, 11, 8), IsActive = true, Created = new DateTime(2026, 11, 3), Updated = new DateTime(2026, 11, 3) },
                new Enrollment { Id = 102, UserId = 102, CourseId = 1, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 11, 6), Updated = new DateTime(2026, 11, 6) },
                new Enrollment { Id = 103, UserId = 104, CourseId = 1, IsCompleted = true, CompletedDate = new DateTime(2026, 11, 9), IsActive = true, Created = new DateTime(2026, 11, 4), Updated = new DateTime(2026, 11, 4) },
                new Enrollment { Id = 104, UserId = 106, CourseId = 1, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 11, 20), Updated = new DateTime(2026, 11, 20) },
                new Enrollment { Id = 105, UserId = 109, CourseId = 1, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 11, 28), Updated = new DateTime(2026, 11, 28) },
                new Enrollment { Id = 106, UserId = 101, CourseId = 2, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 11, 18), Updated = new DateTime(2026, 11, 18) },
                new Enrollment { Id = 107, UserId = 103, CourseId = 2, IsCompleted = true, CompletedDate = new DateTime(2026, 11, 10), IsActive = true, Created = new DateTime(2026, 11, 5), Updated = new DateTime(2026, 11, 5) },
                new Enrollment { Id = 108, UserId = 105, CourseId = 2, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 11, 30), Updated = new DateTime(2026, 11, 30) },
                new Enrollment { Id = 109, UserId = 108, CourseId = 2, IsCompleted = true, CompletedDate = new DateTime(2026, 11, 13), IsActive = true, Created = new DateTime(2026, 11, 8), Updated = new DateTime(2026, 11, 8) },
                new Enrollment { Id = 110, UserId = 103, CourseId = 3, IsCompleted = true, CompletedDate = new DateTime(2026, 11, 14), IsActive = true, Created = new DateTime(2026, 11, 9), Updated = new DateTime(2026, 11, 9) },
                new Enrollment { Id = 111, UserId = 105, CourseId = 3, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 11, 12), Updated = new DateTime(2026, 11, 12) },
                new Enrollment { Id = 112, UserId = 107, CourseId = 3, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 11, 15), Updated = new DateTime(2026, 11, 15) },
                new Enrollment { Id = 113, UserId = 110, CourseId = 3, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 12, 10), Updated = new DateTime(2026, 12, 10) },
                new Enrollment { Id = 114, UserId = 102, CourseId = 4, IsCompleted = true, CompletedDate = new DateTime(2026, 11, 12), IsActive = true, Created = new DateTime(2026, 11, 7), Updated = new DateTime(2026, 11, 7) },
                new Enrollment { Id = 115, UserId = 107, CourseId = 4, IsCompleted = true, CompletedDate = new DateTime(2026, 11, 15), IsActive = true, Created = new DateTime(2026, 11, 10), Updated = new DateTime(2026, 11, 10) },
                new Enrollment { Id = 116, UserId = 110, CourseId = 4, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 11, 25), Updated = new DateTime(2026, 11, 25) },
                new Enrollment { Id = 117, UserId = 104, CourseId = 5, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 11, 22), Updated = new DateTime(2026, 11, 22) },
                new Enrollment { Id = 118, UserId = 106, CourseId = 5, IsCompleted = true, CompletedDate = new DateTime(2026, 11, 11), IsActive = true, Created = new DateTime(2026, 11, 6), Updated = new DateTime(2026, 11, 6) },
                new Enrollment { Id = 119, UserId = 108, CourseId = 5, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 12, 3), Updated = new DateTime(2026, 12, 3) },
                new Enrollment { Id = 120, UserId = 109, CourseId = 5, IsCompleted = true, CompletedDate = new DateTime(2026, 11, 16), IsActive = true, Created = new DateTime(2026, 11, 11), Updated = new DateTime(2026, 11, 11) },
                new Enrollment { Id = 121, UserId = 105, CourseId = 6, IsCompleted = true, CompletedDate = new DateTime(2026, 11, 9), IsActive = true, Created = new DateTime(2026, 11, 4), Updated = new DateTime(2026, 11, 4) },
                new Enrollment { Id = 122, UserId = 107, CourseId = 6, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 11, 27), Updated = new DateTime(2026, 11, 27) },
                new Enrollment { Id = 123, UserId = 109, CourseId = 6, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 11, 19), Updated = new DateTime(2026, 11, 19) },
                new Enrollment { Id = 124, UserId = 110, CourseId = 6, IsCompleted = true, CompletedDate = new DateTime(2026, 11, 13), IsActive = true, Created = new DateTime(2026, 11, 8), Updated = new DateTime(2026, 11, 8) },
                new Enrollment { Id = 125, UserId = 101, CourseId = 6, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 12, 12), Updated = new DateTime(2026, 12, 12) },
                new Enrollment { Id = 126, UserId = 102, CourseId = 7, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 12, 5), Updated = new DateTime(2026, 12, 5) },
                new Enrollment { Id = 127, UserId = 103, CourseId = 7, IsCompleted = false, CompletedDate = null, IsActive = true, Created = new DateTime(2026, 11, 24), Updated = new DateTime(2026, 11, 24) },
                new Enrollment { Id = 128, UserId = 106, CourseId = 7, IsCompleted = true, CompletedDate = new DateTime(2026, 11, 18), IsActive = true, Created = new DateTime(2026, 11, 13), Updated = new DateTime(2026, 11, 13) },
                new Enrollment { Id = 129, UserId = 108, CourseId = 7, IsCompleted = true, CompletedDate = new DateTime(2026, 11, 21), IsActive = true, Created = new DateTime(2026, 11, 16), Updated = new DateTime(2026, 11, 16) }
            );

            // Öğrencilerin izlediği dersler
            modelBuilder.Entity<LessonProgress>().HasData(
                new LessonProgress { Id = 101, UserId = 101, LessonId = 1, IsActive = true, Created = new DateTime(2026, 11, 4), Updated = new DateTime(2026, 11, 4) },
                new LessonProgress { Id = 102, UserId = 101, LessonId = 2, IsActive = true, Created = new DateTime(2026, 11, 5), Updated = new DateTime(2026, 11, 5) },
                new LessonProgress { Id = 103, UserId = 101, LessonId = 3, IsActive = true, Created = new DateTime(2026, 11, 6), Updated = new DateTime(2026, 11, 6) },
                new LessonProgress { Id = 104, UserId = 101, LessonId = 4, IsActive = true, Created = new DateTime(2026, 11, 7), Updated = new DateTime(2026, 11, 7) },
                new LessonProgress { Id = 105, UserId = 101, LessonId = 5, IsActive = true, Created = new DateTime(2026, 11, 8), Updated = new DateTime(2026, 11, 8) },
                new LessonProgress { Id = 106, UserId = 102, LessonId = 1, IsActive = true, Created = new DateTime(2026, 11, 7), Updated = new DateTime(2026, 11, 7) },
                new LessonProgress { Id = 107, UserId = 102, LessonId = 2, IsActive = true, Created = new DateTime(2026, 11, 8), Updated = new DateTime(2026, 11, 8) },
                new LessonProgress { Id = 108, UserId = 102, LessonId = 3, IsActive = true, Created = new DateTime(2026, 11, 9), Updated = new DateTime(2026, 11, 9) },
                new LessonProgress { Id = 109, UserId = 104, LessonId = 1, IsActive = true, Created = new DateTime(2026, 11, 5), Updated = new DateTime(2026, 11, 5) },
                new LessonProgress { Id = 110, UserId = 104, LessonId = 2, IsActive = true, Created = new DateTime(2026, 11, 6), Updated = new DateTime(2026, 11, 6) },
                new LessonProgress { Id = 111, UserId = 104, LessonId = 3, IsActive = true, Created = new DateTime(2026, 11, 7), Updated = new DateTime(2026, 11, 7) },
                new LessonProgress { Id = 112, UserId = 104, LessonId = 4, IsActive = true, Created = new DateTime(2026, 11, 8), Updated = new DateTime(2026, 11, 8) },
                new LessonProgress { Id = 113, UserId = 104, LessonId = 5, IsActive = true, Created = new DateTime(2026, 11, 9), Updated = new DateTime(2026, 11, 9) },
                new LessonProgress { Id = 114, UserId = 106, LessonId = 1, IsActive = true, Created = new DateTime(2026, 11, 21), Updated = new DateTime(2026, 11, 21) },
                new LessonProgress { Id = 115, UserId = 109, LessonId = 1, IsActive = true, Created = new DateTime(2026, 11, 29), Updated = new DateTime(2026, 11, 29) },
                new LessonProgress { Id = 116, UserId = 109, LessonId = 2, IsActive = true, Created = new DateTime(2026, 11, 30), Updated = new DateTime(2026, 11, 30) },
                new LessonProgress { Id = 117, UserId = 101, LessonId = 6, IsActive = true, Created = new DateTime(2026, 11, 19), Updated = new DateTime(2026, 11, 19) },
                new LessonProgress { Id = 118, UserId = 101, LessonId = 7, IsActive = true, Created = new DateTime(2026, 11, 20), Updated = new DateTime(2026, 11, 20) },
                new LessonProgress { Id = 119, UserId = 103, LessonId = 6, IsActive = true, Created = new DateTime(2026, 11, 6), Updated = new DateTime(2026, 11, 6) },
                new LessonProgress { Id = 120, UserId = 103, LessonId = 7, IsActive = true, Created = new DateTime(2026, 11, 7), Updated = new DateTime(2026, 11, 7) },
                new LessonProgress { Id = 121, UserId = 103, LessonId = 8, IsActive = true, Created = new DateTime(2026, 11, 8), Updated = new DateTime(2026, 11, 8) },
                new LessonProgress { Id = 122, UserId = 103, LessonId = 9, IsActive = true, Created = new DateTime(2026, 11, 9), Updated = new DateTime(2026, 11, 9) },
                new LessonProgress { Id = 123, UserId = 105, LessonId = 6, IsActive = true, Created = new DateTime(2026, 12, 1), Updated = new DateTime(2026, 12, 1) },
                new LessonProgress { Id = 124, UserId = 108, LessonId = 6, IsActive = true, Created = new DateTime(2026, 11, 9), Updated = new DateTime(2026, 11, 9) },
                new LessonProgress { Id = 125, UserId = 108, LessonId = 7, IsActive = true, Created = new DateTime(2026, 11, 10), Updated = new DateTime(2026, 11, 10) },
                new LessonProgress { Id = 126, UserId = 108, LessonId = 8, IsActive = true, Created = new DateTime(2026, 11, 11), Updated = new DateTime(2026, 11, 11) },
                new LessonProgress { Id = 127, UserId = 108, LessonId = 9, IsActive = true, Created = new DateTime(2026, 11, 12), Updated = new DateTime(2026, 11, 12) },
                new LessonProgress { Id = 128, UserId = 103, LessonId = 10, IsActive = true, Created = new DateTime(2026, 11, 10), Updated = new DateTime(2026, 11, 10) },
                new LessonProgress { Id = 129, UserId = 103, LessonId = 11, IsActive = true, Created = new DateTime(2026, 11, 11), Updated = new DateTime(2026, 11, 11) },
                new LessonProgress { Id = 130, UserId = 103, LessonId = 12, IsActive = true, Created = new DateTime(2026, 11, 12), Updated = new DateTime(2026, 11, 12) },
                new LessonProgress { Id = 131, UserId = 103, LessonId = 13, IsActive = true, Created = new DateTime(2026, 11, 13), Updated = new DateTime(2026, 11, 13) },
                new LessonProgress { Id = 132, UserId = 105, LessonId = 10, IsActive = true, Created = new DateTime(2026, 11, 13), Updated = new DateTime(2026, 11, 13) },
                new LessonProgress { Id = 133, UserId = 105, LessonId = 11, IsActive = true, Created = new DateTime(2026, 11, 14), Updated = new DateTime(2026, 11, 14) },
                new LessonProgress { Id = 134, UserId = 107, LessonId = 10, IsActive = true, Created = new DateTime(2026, 11, 16), Updated = new DateTime(2026, 11, 16) },
                new LessonProgress { Id = 135, UserId = 107, LessonId = 11, IsActive = true, Created = new DateTime(2026, 11, 17), Updated = new DateTime(2026, 11, 17) },
                new LessonProgress { Id = 136, UserId = 107, LessonId = 12, IsActive = true, Created = new DateTime(2026, 11, 18), Updated = new DateTime(2026, 11, 18) },
                new LessonProgress { Id = 137, UserId = 102, LessonId = 14, IsActive = true, Created = new DateTime(2026, 11, 8), Updated = new DateTime(2026, 11, 8) },
                new LessonProgress { Id = 138, UserId = 102, LessonId = 15, IsActive = true, Created = new DateTime(2026, 11, 9), Updated = new DateTime(2026, 11, 9) },
                new LessonProgress { Id = 139, UserId = 102, LessonId = 16, IsActive = true, Created = new DateTime(2026, 11, 10), Updated = new DateTime(2026, 11, 10) },
                new LessonProgress { Id = 140, UserId = 107, LessonId = 14, IsActive = true, Created = new DateTime(2026, 11, 11), Updated = new DateTime(2026, 11, 11) },
                new LessonProgress { Id = 141, UserId = 107, LessonId = 15, IsActive = true, Created = new DateTime(2026, 11, 12), Updated = new DateTime(2026, 11, 12) },
                new LessonProgress { Id = 142, UserId = 107, LessonId = 16, IsActive = true, Created = new DateTime(2026, 11, 13), Updated = new DateTime(2026, 11, 13) },
                new LessonProgress { Id = 143, UserId = 110, LessonId = 14, IsActive = true, Created = new DateTime(2026, 11, 26), Updated = new DateTime(2026, 11, 26) },
                new LessonProgress { Id = 144, UserId = 104, LessonId = 17, IsActive = true, Created = new DateTime(2026, 11, 23), Updated = new DateTime(2026, 11, 23) },
                new LessonProgress { Id = 145, UserId = 104, LessonId = 18, IsActive = true, Created = new DateTime(2026, 11, 24), Updated = new DateTime(2026, 11, 24) },
                new LessonProgress { Id = 146, UserId = 106, LessonId = 17, IsActive = true, Created = new DateTime(2026, 11, 7), Updated = new DateTime(2026, 11, 7) },
                new LessonProgress { Id = 147, UserId = 106, LessonId = 18, IsActive = true, Created = new DateTime(2026, 11, 8), Updated = new DateTime(2026, 11, 8) },
                new LessonProgress { Id = 148, UserId = 106, LessonId = 19, IsActive = true, Created = new DateTime(2026, 11, 9), Updated = new DateTime(2026, 11, 9) },
                new LessonProgress { Id = 149, UserId = 108, LessonId = 17, IsActive = true, Created = new DateTime(2026, 12, 4), Updated = new DateTime(2026, 12, 4) },
                new LessonProgress { Id = 150, UserId = 109, LessonId = 17, IsActive = true, Created = new DateTime(2026, 11, 12), Updated = new DateTime(2026, 11, 12) },
                new LessonProgress { Id = 151, UserId = 109, LessonId = 18, IsActive = true, Created = new DateTime(2026, 11, 13), Updated = new DateTime(2026, 11, 13) },
                new LessonProgress { Id = 152, UserId = 109, LessonId = 19, IsActive = true, Created = new DateTime(2026, 11, 14), Updated = new DateTime(2026, 11, 14) },
                new LessonProgress { Id = 153, UserId = 105, LessonId = 20, IsActive = true, Created = new DateTime(2026, 11, 5), Updated = new DateTime(2026, 11, 5) },
                new LessonProgress { Id = 154, UserId = 105, LessonId = 21, IsActive = true, Created = new DateTime(2026, 11, 6), Updated = new DateTime(2026, 11, 6) },
                new LessonProgress { Id = 155, UserId = 105, LessonId = 22, IsActive = true, Created = new DateTime(2026, 11, 7), Updated = new DateTime(2026, 11, 7) },
                new LessonProgress { Id = 156, UserId = 107, LessonId = 20, IsActive = true, Created = new DateTime(2026, 11, 28), Updated = new DateTime(2026, 11, 28) },
                new LessonProgress { Id = 157, UserId = 109, LessonId = 20, IsActive = true, Created = new DateTime(2026, 11, 20), Updated = new DateTime(2026, 11, 20) },
                new LessonProgress { Id = 158, UserId = 109, LessonId = 21, IsActive = true, Created = new DateTime(2026, 11, 21), Updated = new DateTime(2026, 11, 21) },
                new LessonProgress { Id = 159, UserId = 110, LessonId = 20, IsActive = true, Created = new DateTime(2026, 11, 9), Updated = new DateTime(2026, 11, 9) },
                new LessonProgress { Id = 160, UserId = 110, LessonId = 21, IsActive = true, Created = new DateTime(2026, 11, 10), Updated = new DateTime(2026, 11, 10) },
                new LessonProgress { Id = 161, UserId = 110, LessonId = 22, IsActive = true, Created = new DateTime(2026, 11, 11), Updated = new DateTime(2026, 11, 11) },
                new LessonProgress { Id = 162, UserId = 102, LessonId = 23, IsActive = true, Created = new DateTime(2026, 12, 6), Updated = new DateTime(2026, 12, 6) },
                new LessonProgress { Id = 163, UserId = 103, LessonId = 23, IsActive = true, Created = new DateTime(2026, 11, 25), Updated = new DateTime(2026, 11, 25) },
                new LessonProgress { Id = 164, UserId = 103, LessonId = 24, IsActive = true, Created = new DateTime(2026, 11, 26), Updated = new DateTime(2026, 11, 26) },
                new LessonProgress { Id = 165, UserId = 106, LessonId = 23, IsActive = true, Created = new DateTime(2026, 11, 14), Updated = new DateTime(2026, 11, 14) },
                new LessonProgress { Id = 166, UserId = 106, LessonId = 24, IsActive = true, Created = new DateTime(2026, 11, 15), Updated = new DateTime(2026, 11, 15) },
                new LessonProgress { Id = 167, UserId = 106, LessonId = 25, IsActive = true, Created = new DateTime(2026, 11, 16), Updated = new DateTime(2026, 11, 16) },
                new LessonProgress { Id = 168, UserId = 108, LessonId = 23, IsActive = true, Created = new DateTime(2026, 11, 17), Updated = new DateTime(2026, 11, 17) },
                new LessonProgress { Id = 169, UserId = 108, LessonId = 24, IsActive = true, Created = new DateTime(2026, 11, 18), Updated = new DateTime(2026, 11, 18) },
                new LessonProgress { Id = 170, UserId = 108, LessonId = 25, IsActive = true, Created = new DateTime(2026, 11, 19), Updated = new DateTime(2026, 11, 19) }
            );

            // Kurs yorumları (IsActive = false olanlar onay bekliyor)
            modelBuilder.Entity<Review>().HasData(
                new Review { Id = 101, UserId = 101, CourseId = 1, Rating = 5, Comment = "Hiç bilmeden başladım, kursu bitirdiğimde küçük programlar yazabiliyordum. Çok teşekkürler!", IsActive = true, Created = new DateTime(2026, 11, 9), Updated = new DateTime(2026, 11, 9) },
                new Review { Id = 102, UserId = 104, CourseId = 1, Rating = 4, Comment = "Sınıflar ve nesneler bölümü çok iyi anlatılmış. Biraz daha alıştırma olsa süper olurdu.", IsActive = true, Created = new DateTime(2026, 11, 10), Updated = new DateTime(2026, 11, 10) },
                new Review { Id = 103, UserId = 102, CourseId = 1, Rating = 5, Comment = "Ahmet hocanın anlatımı sade ve anlaşılır, adım adım ilerliyor.", IsActive = true, Created = new DateTime(2026, 11, 12), Updated = new DateTime(2026, 11, 12) },
                new Review { Id = 104, UserId = 103, CourseId = 2, Rating = 5, Comment = "Repository deseni ve Code-First kısmı ödevimde çok işime yaradı.", IsActive = true, Created = new DateTime(2026, 11, 11), Updated = new DateTime(2026, 11, 11) },
                new Review { Id = 105, UserId = 108, CourseId = 2, Rating = 4, Comment = "MVC mantığını sonunda oturttum. Örnek proje çok faydalı.", IsActive = true, Created = new DateTime(2026, 11, 14), Updated = new DateTime(2026, 11, 14) },
                new Review { Id = 106, UserId = 101, CourseId = 2, Rating = 3, Comment = "İçerik güzel ama bazı konular hızlı geçilmiş, tekrar izlemem gerekti.", IsActive = false, Created = new DateTime(2026, 11, 24), Updated = new DateTime(2026, 11, 24) },
                new Review { Id = 107, UserId = 103, CourseId = 3, Rating = 5, Comment = "Pandas ile veri temizleme dersi tam ihtiyacım olan şeydi.", IsActive = true, Created = new DateTime(2026, 11, 15), Updated = new DateTime(2026, 11, 15) },
                new Review { Id = 108, UserId = 107, CourseId = 3, Rating = 4, Comment = "Grafik çizme kısmı çok keyifliydi, Elif hocaya teşekkürler.", IsActive = true, Created = new DateTime(2026, 11, 21), Updated = new DateTime(2026, 11, 21) },
                new Review { Id = 109, UserId = 105, CourseId = 3, Rating = 4, Comment = "Kurulumdan itibaren anlatılması yeni başlayanlar için çok iyi.", IsActive = true, Created = new DateTime(2026, 11, 18), Updated = new DateTime(2026, 11, 18) },
                new Review { Id = 110, UserId = 102, CourseId = 4, Rating = 5, Comment = "Wireframe ve prototip dersi sayesinde ilk tasarımımı yaptım.", IsActive = true, Created = new DateTime(2026, 11, 13), Updated = new DateTime(2026, 11, 13) },
                new Review { Id = 111, UserId = 107, CourseId = 4, Rating = 5, Comment = "Renk ve tipografi bölümü bakış açımı tamamen değiştirdi.", IsActive = true, Created = new DateTime(2026, 11, 16), Updated = new DateTime(2026, 11, 16) },
                new Review { Id = 112, UserId = 106, CourseId = 5, Rating = 5, Comment = "Güçlü parola ve oltalama konularını herkes bilmeli, çok faydalı bir kurs.", IsActive = true, Created = new DateTime(2026, 11, 12), Updated = new DateTime(2026, 11, 12) },
                new Review { Id = 113, UserId = 109, CourseId = 5, Rating = 4, Comment = "Kısa ama öz bir giriş kursu. Devamını da bekliyoruz.", IsActive = true, Created = new DateTime(2026, 11, 17), Updated = new DateTime(2026, 11, 17) },
                new Review { Id = 114, UserId = 104, CourseId = 5, Rating = 4, Comment = "Saldırı türlerini gerçek örneklerle anlatması çok iyi olmuş.", IsActive = true, Created = new DateTime(2026, 11, 28), Updated = new DateTime(2026, 11, 28) },
                new Review { Id = 115, UserId = 105, CourseId = 6, Rating = 5, Comment = "Günlük konuşma kalıplarını hemen kullanmaya başladım.", IsActive = true, Created = new DateTime(2026, 11, 10), Updated = new DateTime(2026, 11, 10) },
                new Review { Id = 116, UserId = 110, CourseId = 6, Rating = 4, Comment = "Alışveriş diyalogları tatilde çok işime yaradı.", IsActive = true, Created = new DateTime(2026, 11, 14), Updated = new DateTime(2026, 11, 14) },
                new Review { Id = 117, UserId = 109, CourseId = 6, Rating = 4, Comment = "Telaffuz örnekleri olsa daha da iyi olurdu ama genel olarak güzel.", IsActive = false, Created = new DateTime(2026, 11, 25), Updated = new DateTime(2026, 11, 25) },
                new Review { Id = 118, UserId = 106, CourseId = 7, Rating = 5, Comment = "Pomodoro tekniğini uygulamaya başladım, ders çalışma verimim arttı.", IsActive = true, Created = new DateTime(2026, 11, 19), Updated = new DateTime(2026, 11, 19) },
                new Review { Id = 119, UserId = 108, CourseId = 7, Rating = 5, Comment = "Eisenhower matrisi ile işlerimi önceliklendirmeyi öğrendim.", IsActive = true, Created = new DateTime(2026, 11, 22), Updated = new DateTime(2026, 11, 22) },
                new Review { Id = 120, UserId = 103, CourseId = 7, Rating = 4, Comment = "Kısa ve pratik bir kurs, herkese tavsiye ederim.", IsActive = true, Created = new DateTime(2026, 11, 30), Updated = new DateTime(2026, 11, 30) }
            );
        }
    }
}
