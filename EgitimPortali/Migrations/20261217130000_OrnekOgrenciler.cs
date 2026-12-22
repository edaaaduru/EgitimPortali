using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EgitimPortali.Migrations
{
    /// <summary>
    /// 2. migration: Örnek öğrenciler, kurs kayıtları, ders ilerlemeleri ve yorumlar eklenir.
    /// Böylece her kursu farklı öğrenciler almış olur.
    /// </summary>
    public partial class OrnekOgrenciler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "UserName", "NormalizedUserName", "Email", "NormalizedEmail", "EmailConfirmed", "PasswordHash", "SecurityStamp", "ConcurrencyStamp", "LockoutEnabled", "AccessFailedCount", "PhoneNumberConfirmed", "TwoFactorEnabled", "FullName", "PhotoUrl", "Bio", "IsActive", "Created", "Updated" },
                values: new object[,]
                {
                    { 101, "ayse.celik", "AYSE.CELIK", "ayse.celik@mail.com", "AYSE.CELIK@MAIL.COM", true, "AQAAAAIAAYagAAAAEBl6F6nHi1DBb4LiBu4bNKq/TwMD/Ky0yVVPIkGP/Vt7Nz9fLhbOERYj/eVuB1eJnA==", "4DAD2986CE8349606A06E9AB85A0BCC1", "2cb85f3f-4a24-e39a-5d99-8017f5e2fc57", true, 0, false, false, "Ayşe Çelik", "no-img.png", "", true, new DateTime(2026, 11, 2), new DateTime(2026, 11, 2) },
                    { 102, "burak.sahin", "BURAK.SAHIN", "burak.sahin@mail.com", "BURAK.SAHIN@MAIL.COM", true, "AQAAAAIAAYagAAAAEN7r4RWzL4uhdJ6RS1bv4cDBx26IPcMbiS2jLphHHTZRswFT/WzVwNBWHYLXwRZO3A==", "8A4996EFB447C0CEB48438B5C41F9DFD", "eae0d2c1-1c33-9464-473d-212ba950666d", true, 0, false, false, "Burak Şahin", "no-img.png", "", true, new DateTime(2026, 11, 2), new DateTime(2026, 11, 2) },
                    { 103, "zeynep.arslan", "ZEYNEP.ARSLAN", "zeynep.arslan@mail.com", "ZEYNEP.ARSLAN@MAIL.COM", true, "AQAAAAIAAYagAAAAEEYD0m4pUW6ucIwuqZaTzhbmrZOO+zqKUV3L0nqZ8xjkh0q3NylzBbXxkvGq5tn2ZA==", "D0B0090D625909923FB81D2706E55426", "dc159e6a-409c-38f2-6b68-b48ebf13c171", true, 0, false, false, "Zeynep Arslan", "no-img.png", "", true, new DateTime(2026, 11, 2), new DateTime(2026, 11, 2) },
                    { 104, "emre.ozturk", "EMRE.OZTURK", "emre.ozturk@mail.com", "EMRE.OZTURK@MAIL.COM", true, "AQAAAAIAAYagAAAAEIf/Ij44wVWvN5wiwY5TjCImFiuA0FnPL0n0B93K0slK/eITMdGuomZul7veHuTy1g==", "A3F96F0E51436D1FCD68615C80690847", "b969ec07-f1f8-3a79-af37-1d87d8a8f065", true, 0, false, false, "Emre Öztürk", "no-img.png", "", true, new DateTime(2026, 11, 2), new DateTime(2026, 11, 2) },
                    { 105, "selin.aydin", "SELIN.AYDIN", "selin.aydin@mail.com", "SELIN.AYDIN@MAIL.COM", true, "AQAAAAIAAYagAAAAECHXGE8SqqGoLcaCBEseWYt8ocpWJx1aNlF/Ty/dRv0ZjCVpBY0JBbEDvflxLTHF0Q==", "8D1A6BFFFF9A39142335E9E266CEA9FA", "caa7e9bf-d007-24a1-23cf-493f0febddf8", true, 0, false, false, "Selin Aydın", "no-img.png", "", true, new DateTime(2026, 11, 2), new DateTime(2026, 11, 2) },
                    { 106, "can.yildiz", "CAN.YILDIZ", "can.yildiz@mail.com", "CAN.YILDIZ@MAIL.COM", true, "AQAAAAIAAYagAAAAEBeYx5k2DE7z1T5gzGWD5Osvo77u2L6vsVwOTkJmQOhwCR+P2bOxaWGmzv6MwJm50Q==", "E1FF83AB26A2658F32521553E014BE00", "cd425ec3-8f13-8999-8869-510db4a02517", true, 0, false, false, "Can Yıldız", "no-img.png", "", true, new DateTime(2026, 11, 2), new DateTime(2026, 11, 2) },
                    { 107, "merve.koc", "MERVE.KOC", "merve.koc@mail.com", "MERVE.KOC@MAIL.COM", true, "AQAAAAIAAYagAAAAEA83wCst1017XQS/6LyCuD5YmhbCsssp1YUTTyEJo/ikOUHuesHELhUknpDI2U7Qvg==", "54BEC7D835C33744AF929A91F4873115", "b730d88f-e1e8-a4aa-1f9d-b8dd8a3b09dd", true, 0, false, false, "Merve Koç", "no-img.png", "", true, new DateTime(2026, 11, 2), new DateTime(2026, 11, 2) },
                    { 108, "oguz.polat", "OGUZ.POLAT", "oguz.polat@mail.com", "OGUZ.POLAT@MAIL.COM", true, "AQAAAAIAAYagAAAAEL9qk/20uerO/6X3qo1Q0t4EZU4ausWlgCqUwylQQIjZkxqjdWawKLzI4SNSiyjLRw==", "68E06B0C4F27B35C11B5AECDA386A3A0", "dbd5f6d2-f095-29af-81dd-a9da14f50791", true, 0, false, false, "Oğuz Polat", "no-img.png", "", true, new DateTime(2026, 11, 2), new DateTime(2026, 11, 2) },
                    { 109, "deniz.kurt", "DENIZ.KURT", "deniz.kurt@mail.com", "DENIZ.KURT@MAIL.COM", true, "AQAAAAIAAYagAAAAEJuSiL27AiRpHMBj/SkqS3kOGPR/Qt2LEkYNV1toSypIC1JkE+FbVrctAulVul7s0A==", "9995D8AAFF0F3B81A3E2889C795E846B", "689edcd6-cfec-9e2c-aebf-999324405d96", true, 0, false, false, "Deniz Kurt", "no-img.png", "", true, new DateTime(2026, 11, 2), new DateTime(2026, 11, 2) },
                    { 110, "ece.sen", "ECE.SEN", "ece.sen@mail.com", "ECE.SEN@MAIL.COM", true, "AQAAAAIAAYagAAAAEDEsv8nw3NTEqlJs+OUTfxSn9U7NiHD+lQkw8cqwzFnMzhc9m/8KyhWWZ104ro/8ew==", "561D2417EB837BA8818DCED3D0398C72", "925b1ec9-5f48-07bc-6eca-ce3c0490ca26", true, 0, false, false, "Ece Şen", "no-img.png", "", true, new DateTime(2026, 11, 2), new DateTime(2026, 11, 2) }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "UserId", "RoleId" },
                values: new object[,]
                {
                    { 101, 3 },
                    { 102, 3 },
                    { 103, 3 },
                    { 104, 3 },
                    { 105, 3 },
                    { 106, 3 },
                    { 107, 3 },
                    { 108, 3 },
                    { 109, 3 },
                    { 110, 3 }
                });

            migrationBuilder.InsertData(
                table: "Enrollments",
                columns: new[] { "Id", "UserId", "CourseId", "IsCompleted", "CompletedDate", "IsActive", "Created", "Updated" },
                values: new object[,]
                {
                    { 101, 101, 1, true, new DateTime(2026, 11, 8), true, new DateTime(2026, 11, 3), new DateTime(2026, 11, 3) },
                    { 102, 102, 1, false, null, true, new DateTime(2026, 11, 6), new DateTime(2026, 11, 6) },
                    { 103, 104, 1, true, new DateTime(2026, 11, 9), true, new DateTime(2026, 11, 4), new DateTime(2026, 11, 4) },
                    { 104, 106, 1, false, null, true, new DateTime(2026, 11, 20), new DateTime(2026, 11, 20) },
                    { 105, 109, 1, false, null, true, new DateTime(2026, 11, 28), new DateTime(2026, 11, 28) },
                    { 106, 101, 2, false, null, true, new DateTime(2026, 11, 18), new DateTime(2026, 11, 18) },
                    { 107, 103, 2, true, new DateTime(2026, 11, 10), true, new DateTime(2026, 11, 5), new DateTime(2026, 11, 5) },
                    { 108, 105, 2, false, null, true, new DateTime(2026, 11, 30), new DateTime(2026, 11, 30) },
                    { 109, 108, 2, true, new DateTime(2026, 11, 13), true, new DateTime(2026, 11, 8), new DateTime(2026, 11, 8) },
                    { 110, 103, 3, true, new DateTime(2026, 11, 14), true, new DateTime(2026, 11, 9), new DateTime(2026, 11, 9) },
                    { 111, 105, 3, false, null, true, new DateTime(2026, 11, 12), new DateTime(2026, 11, 12) },
                    { 112, 107, 3, false, null, true, new DateTime(2026, 11, 15), new DateTime(2026, 11, 15) },
                    { 113, 110, 3, false, null, true, new DateTime(2026, 12, 10), new DateTime(2026, 12, 10) },
                    { 114, 102, 4, true, new DateTime(2026, 11, 12), true, new DateTime(2026, 11, 7), new DateTime(2026, 11, 7) },
                    { 115, 107, 4, true, new DateTime(2026, 11, 15), true, new DateTime(2026, 11, 10), new DateTime(2026, 11, 10) },
                    { 116, 110, 4, false, null, true, new DateTime(2026, 11, 25), new DateTime(2026, 11, 25) },
                    { 117, 104, 5, false, null, true, new DateTime(2026, 11, 22), new DateTime(2026, 11, 22) },
                    { 118, 106, 5, true, new DateTime(2026, 11, 11), true, new DateTime(2026, 11, 6), new DateTime(2026, 11, 6) },
                    { 119, 108, 5, false, null, true, new DateTime(2026, 12, 3), new DateTime(2026, 12, 3) },
                    { 120, 109, 5, true, new DateTime(2026, 11, 16), true, new DateTime(2026, 11, 11), new DateTime(2026, 11, 11) },
                    { 121, 105, 6, true, new DateTime(2026, 11, 9), true, new DateTime(2026, 11, 4), new DateTime(2026, 11, 4) },
                    { 122, 107, 6, false, null, true, new DateTime(2026, 11, 27), new DateTime(2026, 11, 27) },
                    { 123, 109, 6, false, null, true, new DateTime(2026, 11, 19), new DateTime(2026, 11, 19) },
                    { 124, 110, 6, true, new DateTime(2026, 11, 13), true, new DateTime(2026, 11, 8), new DateTime(2026, 11, 8) },
                    { 125, 101, 6, false, null, true, new DateTime(2026, 12, 12), new DateTime(2026, 12, 12) },
                    { 126, 102, 7, false, null, true, new DateTime(2026, 12, 5), new DateTime(2026, 12, 5) },
                    { 127, 103, 7, false, null, true, new DateTime(2026, 11, 24), new DateTime(2026, 11, 24) },
                    { 128, 106, 7, true, new DateTime(2026, 11, 18), true, new DateTime(2026, 11, 13), new DateTime(2026, 11, 13) },
                    { 129, 108, 7, true, new DateTime(2026, 11, 21), true, new DateTime(2026, 11, 16), new DateTime(2026, 11, 16) }
                });

            migrationBuilder.InsertData(
                table: "LessonProgresses",
                columns: new[] { "Id", "UserId", "LessonId", "IsActive", "Created", "Updated" },
                values: new object[,]
                {
                    { 101, 101, 1, true, new DateTime(2026, 11, 4), new DateTime(2026, 11, 4) },
                    { 102, 101, 2, true, new DateTime(2026, 11, 5), new DateTime(2026, 11, 5) },
                    { 103, 101, 3, true, new DateTime(2026, 11, 6), new DateTime(2026, 11, 6) },
                    { 104, 101, 4, true, new DateTime(2026, 11, 7), new DateTime(2026, 11, 7) },
                    { 105, 101, 5, true, new DateTime(2026, 11, 8), new DateTime(2026, 11, 8) },
                    { 106, 102, 1, true, new DateTime(2026, 11, 7), new DateTime(2026, 11, 7) },
                    { 107, 102, 2, true, new DateTime(2026, 11, 8), new DateTime(2026, 11, 8) },
                    { 108, 102, 3, true, new DateTime(2026, 11, 9), new DateTime(2026, 11, 9) },
                    { 109, 104, 1, true, new DateTime(2026, 11, 5), new DateTime(2026, 11, 5) },
                    { 110, 104, 2, true, new DateTime(2026, 11, 6), new DateTime(2026, 11, 6) },
                    { 111, 104, 3, true, new DateTime(2026, 11, 7), new DateTime(2026, 11, 7) },
                    { 112, 104, 4, true, new DateTime(2026, 11, 8), new DateTime(2026, 11, 8) },
                    { 113, 104, 5, true, new DateTime(2026, 11, 9), new DateTime(2026, 11, 9) },
                    { 114, 106, 1, true, new DateTime(2026, 11, 21), new DateTime(2026, 11, 21) },
                    { 115, 109, 1, true, new DateTime(2026, 11, 29), new DateTime(2026, 11, 29) },
                    { 116, 109, 2, true, new DateTime(2026, 11, 30), new DateTime(2026, 11, 30) },
                    { 117, 101, 6, true, new DateTime(2026, 11, 19), new DateTime(2026, 11, 19) },
                    { 118, 101, 7, true, new DateTime(2026, 11, 20), new DateTime(2026, 11, 20) },
                    { 119, 103, 6, true, new DateTime(2026, 11, 6), new DateTime(2026, 11, 6) },
                    { 120, 103, 7, true, new DateTime(2026, 11, 7), new DateTime(2026, 11, 7) },
                    { 121, 103, 8, true, new DateTime(2026, 11, 8), new DateTime(2026, 11, 8) },
                    { 122, 103, 9, true, new DateTime(2026, 11, 9), new DateTime(2026, 11, 9) },
                    { 123, 105, 6, true, new DateTime(2026, 12, 1), new DateTime(2026, 12, 1) },
                    { 124, 108, 6, true, new DateTime(2026, 11, 9), new DateTime(2026, 11, 9) },
                    { 125, 108, 7, true, new DateTime(2026, 11, 10), new DateTime(2026, 11, 10) },
                    { 126, 108, 8, true, new DateTime(2026, 11, 11), new DateTime(2026, 11, 11) },
                    { 127, 108, 9, true, new DateTime(2026, 11, 12), new DateTime(2026, 11, 12) },
                    { 128, 103, 10, true, new DateTime(2026, 11, 10), new DateTime(2026, 11, 10) },
                    { 129, 103, 11, true, new DateTime(2026, 11, 11), new DateTime(2026, 11, 11) },
                    { 130, 103, 12, true, new DateTime(2026, 11, 12), new DateTime(2026, 11, 12) },
                    { 131, 103, 13, true, new DateTime(2026, 11, 13), new DateTime(2026, 11, 13) },
                    { 132, 105, 10, true, new DateTime(2026, 11, 13), new DateTime(2026, 11, 13) },
                    { 133, 105, 11, true, new DateTime(2026, 11, 14), new DateTime(2026, 11, 14) },
                    { 134, 107, 10, true, new DateTime(2026, 11, 16), new DateTime(2026, 11, 16) },
                    { 135, 107, 11, true, new DateTime(2026, 11, 17), new DateTime(2026, 11, 17) },
                    { 136, 107, 12, true, new DateTime(2026, 11, 18), new DateTime(2026, 11, 18) },
                    { 137, 102, 14, true, new DateTime(2026, 11, 8), new DateTime(2026, 11, 8) },
                    { 138, 102, 15, true, new DateTime(2026, 11, 9), new DateTime(2026, 11, 9) },
                    { 139, 102, 16, true, new DateTime(2026, 11, 10), new DateTime(2026, 11, 10) },
                    { 140, 107, 14, true, new DateTime(2026, 11, 11), new DateTime(2026, 11, 11) },
                    { 141, 107, 15, true, new DateTime(2026, 11, 12), new DateTime(2026, 11, 12) },
                    { 142, 107, 16, true, new DateTime(2026, 11, 13), new DateTime(2026, 11, 13) },
                    { 143, 110, 14, true, new DateTime(2026, 11, 26), new DateTime(2026, 11, 26) },
                    { 144, 104, 17, true, new DateTime(2026, 11, 23), new DateTime(2026, 11, 23) },
                    { 145, 104, 18, true, new DateTime(2026, 11, 24), new DateTime(2026, 11, 24) },
                    { 146, 106, 17, true, new DateTime(2026, 11, 7), new DateTime(2026, 11, 7) },
                    { 147, 106, 18, true, new DateTime(2026, 11, 8), new DateTime(2026, 11, 8) },
                    { 148, 106, 19, true, new DateTime(2026, 11, 9), new DateTime(2026, 11, 9) },
                    { 149, 108, 17, true, new DateTime(2026, 12, 4), new DateTime(2026, 12, 4) },
                    { 150, 109, 17, true, new DateTime(2026, 11, 12), new DateTime(2026, 11, 12) },
                    { 151, 109, 18, true, new DateTime(2026, 11, 13), new DateTime(2026, 11, 13) },
                    { 152, 109, 19, true, new DateTime(2026, 11, 14), new DateTime(2026, 11, 14) },
                    { 153, 105, 20, true, new DateTime(2026, 11, 5), new DateTime(2026, 11, 5) },
                    { 154, 105, 21, true, new DateTime(2026, 11, 6), new DateTime(2026, 11, 6) },
                    { 155, 105, 22, true, new DateTime(2026, 11, 7), new DateTime(2026, 11, 7) },
                    { 156, 107, 20, true, new DateTime(2026, 11, 28), new DateTime(2026, 11, 28) },
                    { 157, 109, 20, true, new DateTime(2026, 11, 20), new DateTime(2026, 11, 20) },
                    { 158, 109, 21, true, new DateTime(2026, 11, 21), new DateTime(2026, 11, 21) },
                    { 159, 110, 20, true, new DateTime(2026, 11, 9), new DateTime(2026, 11, 9) },
                    { 160, 110, 21, true, new DateTime(2026, 11, 10), new DateTime(2026, 11, 10) },
                    { 161, 110, 22, true, new DateTime(2026, 11, 11), new DateTime(2026, 11, 11) },
                    { 162, 102, 23, true, new DateTime(2026, 12, 6), new DateTime(2026, 12, 6) },
                    { 163, 103, 23, true, new DateTime(2026, 11, 25), new DateTime(2026, 11, 25) },
                    { 164, 103, 24, true, new DateTime(2026, 11, 26), new DateTime(2026, 11, 26) },
                    { 165, 106, 23, true, new DateTime(2026, 11, 14), new DateTime(2026, 11, 14) },
                    { 166, 106, 24, true, new DateTime(2026, 11, 15), new DateTime(2026, 11, 15) },
                    { 167, 106, 25, true, new DateTime(2026, 11, 16), new DateTime(2026, 11, 16) },
                    { 168, 108, 23, true, new DateTime(2026, 11, 17), new DateTime(2026, 11, 17) },
                    { 169, 108, 24, true, new DateTime(2026, 11, 18), new DateTime(2026, 11, 18) },
                    { 170, 108, 25, true, new DateTime(2026, 11, 19), new DateTime(2026, 11, 19) }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "UserId", "CourseId", "Rating", "Comment", "IsActive", "Created", "Updated" },
                values: new object[,]
                {
                    { 101, 101, 1, 5, "Hiç bilmeden başladım, kursu bitirdiğimde küçük programlar yazabiliyordum. Çok teşekkürler!", true, new DateTime(2026, 11, 9), new DateTime(2026, 11, 9) },
                    { 102, 104, 1, 4, "Sınıflar ve nesneler bölümü çok iyi anlatılmış. Biraz daha alıştırma olsa süper olurdu.", true, new DateTime(2026, 11, 10), new DateTime(2026, 11, 10) },
                    { 103, 102, 1, 5, "Ahmet hocanın anlatımı sade ve anlaşılır, adım adım ilerliyor.", true, new DateTime(2026, 11, 12), new DateTime(2026, 11, 12) },
                    { 104, 103, 2, 5, "Repository deseni ve Code-First kısmı ödevimde çok işime yaradı.", true, new DateTime(2026, 11, 11), new DateTime(2026, 11, 11) },
                    { 105, 108, 2, 4, "MVC mantığını sonunda oturttum. Örnek proje çok faydalı.", true, new DateTime(2026, 11, 14), new DateTime(2026, 11, 14) },
                    { 106, 101, 2, 3, "İçerik güzel ama bazı konular hızlı geçilmiş, tekrar izlemem gerekti.", false, new DateTime(2026, 11, 24), new DateTime(2026, 11, 24) },
                    { 107, 103, 3, 5, "Pandas ile veri temizleme dersi tam ihtiyacım olan şeydi.", true, new DateTime(2026, 11, 15), new DateTime(2026, 11, 15) },
                    { 108, 107, 3, 4, "Grafik çizme kısmı çok keyifliydi, Elif hocaya teşekkürler.", true, new DateTime(2026, 11, 21), new DateTime(2026, 11, 21) },
                    { 109, 105, 3, 4, "Kurulumdan itibaren anlatılması yeni başlayanlar için çok iyi.", true, new DateTime(2026, 11, 18), new DateTime(2026, 11, 18) },
                    { 110, 102, 4, 5, "Wireframe ve prototip dersi sayesinde ilk tasarımımı yaptım.", true, new DateTime(2026, 11, 13), new DateTime(2026, 11, 13) },
                    { 111, 107, 4, 5, "Renk ve tipografi bölümü bakış açımı tamamen değiştirdi.", true, new DateTime(2026, 11, 16), new DateTime(2026, 11, 16) },
                    { 112, 106, 5, 5, "Güçlü parola ve oltalama konularını herkes bilmeli, çok faydalı bir kurs.", true, new DateTime(2026, 11, 12), new DateTime(2026, 11, 12) },
                    { 113, 109, 5, 4, "Kısa ama öz bir giriş kursu. Devamını da bekliyoruz.", true, new DateTime(2026, 11, 17), new DateTime(2026, 11, 17) },
                    { 114, 104, 5, 4, "Saldırı türlerini gerçek örneklerle anlatması çok iyi olmuş.", true, new DateTime(2026, 11, 28), new DateTime(2026, 11, 28) },
                    { 115, 105, 6, 5, "Günlük konuşma kalıplarını hemen kullanmaya başladım.", true, new DateTime(2026, 11, 10), new DateTime(2026, 11, 10) },
                    { 116, 110, 6, 4, "Alışveriş diyalogları tatilde çok işime yaradı.", true, new DateTime(2026, 11, 14), new DateTime(2026, 11, 14) },
                    { 117, 109, 6, 4, "Telaffuz örnekleri olsa daha da iyi olurdu ama genel olarak güzel.", false, new DateTime(2026, 11, 25), new DateTime(2026, 11, 25) },
                    { 118, 106, 7, 5, "Pomodoro tekniğini uygulamaya başladım, ders çalışma verimim arttı.", true, new DateTime(2026, 11, 19), new DateTime(2026, 11, 19) },
                    { 119, 108, 7, 5, "Eisenhower matrisi ile işlerimi önceliklendirmeyi öğrendim.", true, new DateTime(2026, 11, 22), new DateTime(2026, 11, 22) },
                    { 120, 103, 7, 4, "Kısa ve pratik bir kurs, herkese tavsiye ederim.", true, new DateTime(2026, 11, 30), new DateTime(2026, 11, 30) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValues: new object[] { 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113, 114, 115, 116, 117, 118, 119, 120 });

            migrationBuilder.DeleteData(
                table: "LessonProgresses",
                keyColumn: "Id",
                keyValues: new object[] { 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113, 114, 115, 116, 117, 118, 119, 120, 121, 122, 123, 124, 125, 126, 127, 128, 129, 130, 131, 132, 133, 134, 135, 136, 137, 138, 139, 140, 141, 142, 143, 144, 145, 146, 147, 148, 149, 150, 151, 152, 153, 154, 155, 156, 157, 158, 159, 160, 161, 162, 163, 164, 165, 166, 167, 168, 169, 170 });

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValues: new object[] { 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113, 114, 115, 116, 117, 118, 119, 120, 121, 122, 123, 124, 125, 126, 127, 128, 129 });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "UserId", "RoleId" },
                keyValues: new object[,] { { 101, 3 }, { 102, 3 }, { 103, 3 }, { 104, 3 }, { 105, 3 }, { 106, 3 }, { 107, 3 }, { 108, 3 }, { 109, 3 }, { 110, 3 } });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValues: new object[] { 101, 102, 103, 104, 105, 106, 107, 108, 109, 110 });
        }
    }
}
