using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NETCore.Encrypt.Extensions;

#nullable disable

namespace EgitimPortali.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var pw = ("123456" + "EGT.2026!Portal").MD5();

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Announcements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Announcements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    InstructorId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Courses_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Courses_Users_InstructorId",
                        column: x => x.InstructorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Lessons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderNo = table.Column<int>(type: "int", nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    IsPreview = table.Column<bool>(type: "bit", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lessons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lessons_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Enrollments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    CompletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enrollments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enrollments_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Enrollments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LessonProgresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LessonId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonProgresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LessonProgresses_Lessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "Lessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LessonProgresses_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true,
                filter: "[UserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_CategoryId",
                table: "Courses",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_InstructorId",
                table: "Courses",
                column: "InstructorId");

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_CourseId",
                table: "Lessons",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_CourseId",
                table: "Enrollments",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_UserId_CourseId",
                table: "Enrollments",
                columns: new[] { "UserId", "CourseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LessonProgresses_LessonId",
                table: "LessonProgresses",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_LessonProgresses_UserId_LessonId",
                table: "LessonProgresses",
                columns: new[] { "UserId", "LessonId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_CourseId",
                table: "Reviews",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId",
                table: "Reviews",
                column: "UserId");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "FullName", "UserName", "Email", "Password", "Role", "PhotoUrl", "Bio", "IsActive", "Created", "Updated" },
                values: new object[,]
                {
                    { 1, "Site Yöneticisi", "admin", "admin@egitimportali.com", pw, "Admin", "no-img.png", "", true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Ahmet Yılmaz", "ahmet", "ahmet@egitimportali.com", pw, "Egitmen", "no-img.png", "10 yıllık yazılım geliştirici. C#, .NET ve siber güvenlik alanlarında eğitimler veriyor.", true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Elif Demir", "elif", "elif@egitimportali.com", pw, "Egitmen", "no-img.png", "Veri analisti ve tasarımcı. Python, UI/UX ve kişisel gelişim konularında eğitmen.", true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "Mehmet Kaya", "mehmet", "mehmet@egitimportali.com", pw, "Uye", "no-img.png", "", true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name", "Description", "Icon", "IsActive", "Created", "Updated" },
                values: new object[,]
                {
                    { 1, "Yazılım Geliştirme", "Programlama dilleri ve web geliştirme", "fa-code", true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Veri Bilimi", "Veri analizi ve yapay zekâ", "fa-chart-bar", true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Tasarım", "Grafik ve arayüz tasarımı", "fa-paint-brush", true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "Siber Güvenlik", "Bilgi ve ağ güvenliği", "fa-shield-alt", true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "Yabancı Dil", "İngilizce ve diğer diller", "fa-language", true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "Kişisel Gelişim", "Verimlilik ve iletişim becerileri", "fa-lightbulb", true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Announcements",
                columns: new[] { "Id", "Title", "Content", "IsActive", "Created", "Updated" },
                values: new object[,]
                {
                    { 1, "Eğitim Portalımız Yayında!", "Tüm eğitimlerimize ücretsiz kayıt olabilir, tamamladığınız kurslar için sertifika alabilirsiniz.", true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Yeni Kurslar Eklendi", "Siber Güvenlik ve Veri Bilimi kategorilerine yeni kurslar eklendi.", true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Title", "ShortDescription", "Description", "ImageUrl", "Level", "Price", "IsFeatured", "CategoryId", "InstructorId", "IsActive", "Created", "Updated" },
                values: new object[,]
                {
                    { 1, "Sıfırdan C# Programlama", "Değişkenlerden nesne yönelimli programlamaya kadar C# dilini adım adım öğrenin.", "Bu kursta C# programlama dilinin temellerini sıfırdan öğreneceksiniz. Değişkenler, veri tipleri, koşullar, döngüler, metotlar ve nesne yönelimli programlama konularını örneklerle işliyoruz. Kurs sonunda kendi konsol uygulamalarınızı yazabilecek seviyeye geleceksiniz.", "course-1.svg", "Başlangıç", 0m, true, 1, 2, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "ASP.NET Core MVC ile Web Geliştirme", "Model-View-Controller mimarisiyle veritabanı destekli web uygulamaları geliştirin.", "ASP.NET Core MVC ile modern web uygulamaları geliştirmeyi öğrenin. Entity Framework Core ile Code-First yaklaşımı, Repository deseni, Cookie tabanlı oturum yönetimi ve Bootstrap ile arayüz tasarımı konularını gerçek bir proje üzerinden işliyoruz.", "course-2.svg", "Orta", 0m, true, 1, 2, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Python ile Veri Analizi", "Pandas ve Matplotlib ile veriyi okuyun, temizleyin ve görselleştirin.", "Bu kursta Python'un veri analizi kütüphanelerini kullanarak gerçek veri setleri üzerinde çalışacağız. Veri okuma, temizleme, gruplama ve grafik çizme adımlarını uygulamalı olarak öğreneceksiniz.", "course-3.svg", "Başlangıç", 0m, true, 2, 3, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "UI/UX Tasarımın Temelleri", "Kullanıcı odaklı arayüz tasarımının prensiplerini ve araçlarını keşfedin.", "Kullanıcı deneyimi ve arayüz tasarımının temel prensiplerini öğrenin. Renk, tipografi, hizalama, kullanıcı araştırması ve prototipleme konularını örnek projelerle işliyoruz.", "course-4.svg", "Başlangıç", 0m, false, 3, 3, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "Siber Güvenliğe Giriş", "Temel güvenlik kavramlarını, saldırı türlerini ve korunma yöntemlerini öğrenin.", "Siber güvenliğin temel kavramlarını, yaygın saldırı türlerini ve bireysel ile kurumsal korunma yöntemlerini öğrenin. Güçlü parola, iki adımlı doğrulama, oltalama saldırıları ve ağ güvenliği konularını işliyoruz.", "course-5.svg", "Başlangıç", 0m, true, 4, 2, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "Günlük İngilizce Konuşma", "Günlük hayatta en çok kullanılan kalıplarla akıcı konuşmaya başlayın.", "Günlük hayatta en sık karşılaşılan durumlarda kullanabileceğiniz İngilizce kalıpları öğrenin. Tanışma, alışveriş, yol tarifi ve restoran gibi konularda diyalog örnekleriyle pratik yapıyoruz.", "course-6.svg", "Başlangıç", 0m, false, 5, 3, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, "Etkili Zaman Yönetimi", "Önceliklendirme teknikleriyle daha verimli çalışmayı öğrenin.", "Zamanınızı daha verimli kullanmanızı sağlayacak teknikleri öğrenin. Önceliklendirme, Pomodoro tekniği, hedef belirleme ve erteleme alışkanlığıyla mücadele konularını işliyoruz.", "course-7.svg", "Başlangıç", 0m, false, 6, 3, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Lessons",
                columns: new[] { "Id", "CourseId", "OrderNo", "Title", "Content", "VideoUrl", "DurationMinutes", "IsPreview", "IsActive", "Created", "Updated" },
                values: new object[,]
                {
                    { 1, 1, 1, "C# ve .NET'e Giriş", "Bu derste C# dilinin ne olduğunu, .NET platformunu ve Visual Studio kurulumunu inceliyoruz.", "", 12, true, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 1, 2, "Değişkenler ve Veri Tipleri", "int, string, bool, double gibi temel veri tiplerini ve değişken tanımlamayı öğreniyoruz.", "", 18, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 1, 3, "Koşullar ve Döngüler", "if-else, switch, for, while ve foreach yapılarını örneklerle inceliyoruz.", "", 22, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 1, 4, "Metotlar", "Metot tanımlama, parametre ve geri dönüş değerleri konularını işliyoruz.", "", 20, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 1, 5, "Sınıflar ve Nesneler", "Nesne yönelimli programlamanın temeli olan sınıf ve nesne kavramlarını öğreniyoruz.", "", 25, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, 2, 1, "MVC Mimarisi Nedir?", "Model, View ve Controller katmanlarının görevlerini ve aralarındaki ilişkiyi inceliyoruz.", "", 15, true, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, 2, 2, "Entity Framework Core ve Code-First", "DbContext, entity sınıfları ve Migration işlemleriyle veritabanı oluşturuyoruz.", "", 28, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, 2, 3, "Repository Deseni", "Generic Repository yapısını kurarak veri erişimini tek noktada topluyoruz.", "", 24, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, 2, 4, "Cookie ile Oturum Açma", "Claims ve Cookie Authentication ile giriş ve rol bazlı yetkilendirme yapıyoruz.", "", 26, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, 3, 1, "Python Kurulumu ve Jupyter", "Python ve Jupyter Notebook kurulumunu yaparak ilk kodlarımızı yazıyoruz.", "", 14, true, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, 3, 2, "Pandas ile Veri Okuma", "CSV ve Excel dosyalarını DataFrame olarak okuyup inceliyoruz.", "", 21, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, 3, 3, "Veri Temizleme", "Eksik ve hatalı verileri tespit edip düzeltme yöntemlerini öğreniyoruz.", "", 23, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, 3, 4, "Matplotlib ile Görselleştirme", "Çizgi, sütun ve pasta grafikleriyle verileri görselleştiriyoruz.", "", 19, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, 4, 1, "UI ve UX Arasındaki Fark", "Arayüz tasarımı ile kullanıcı deneyimi kavramlarını karşılaştırıyoruz.", "", 10, true, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, 4, 2, "Renk ve Tipografi", "Doğru renk paleti ve yazı tipi seçiminin önemini inceliyoruz.", "", 17, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, 4, 3, "Wireframe ve Prototip", "Fikirlerimizi taslak ve prototiplere dönüştürmeyi öğreniyoruz.", "", 20, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 17, 5, 1, "Siber Güvenlik Nedir?", "Gizlilik, bütünlük ve erişilebilirlik ilkelerini öğreniyoruz.", "", 13, true, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 18, 5, 2, "Yaygın Saldırı Türleri", "Oltalama, zararlı yazılım ve parola saldırılarını inceliyoruz.", "", 19, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 19, 5, 3, "Korunma Yöntemleri", "Güçlü parola, güncelleme ve yedekleme alışkanlıklarını ele alıyoruz.", "", 16, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 20, 6, 1, "Tanışma ve Selamlaşma", "Kendini tanıtma ve selamlaşma kalıplarını öğreniyoruz.", "", 11, true, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 21, 6, 2, "Alışveriş Diyalogları", "Mağazada ve markette kullanılan ifadeleri pratik ediyoruz.", "", 15, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 22, 6, 3, "Yol Tarifi Sorma", "Yön sorma ve tarif etme kalıplarını öğreniyoruz.", "", 14, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 23, 7, 1, "Zaman Yönetiminin Önemi", "Zamanı verimli kullanmanın iş ve okul hayatına etkilerini inceliyoruz.", "", 9, true, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 24, 7, 2, "Önceliklendirme Teknikleri", "Eisenhower matrisi ile işleri önem ve aciliyete göre sıralıyoruz.", "", 16, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 25, 7, 3, "Pomodoro Tekniği", "25 dakikalık odaklanma döngüleriyle verimli çalışmayı öğreniyoruz.", "", 12, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Enrollments",
                columns: new[] { "Id", "UserId", "CourseId", "IsCompleted", "IsActive", "Created", "Updated" },
                values: new object[,]
                {
                    { 1, 4, 1, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 4, 3, false, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "LessonProgresses",
                columns: new[] { "Id", "UserId", "LessonId", "IsActive", "Created", "Updated" },
                values: new object[,]
                {
                    { 1, 4, 1, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 4, 2, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 4, 10, true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "UserId", "CourseId", "Rating", "Comment", "IsActive", "Created", "Updated" },
                values: new object[,]
                {
                    { 1, 4, 1, 5, "Anlatım çok açık ve anlaşılır, yeni başlayanlar için harika bir kurs.", true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 4, 3, 4, "Örnekler çok faydalı, biraz daha uzun olabilirdi.", true, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 3, 1, 4, "Konular güzel sıralanmış, tavsiye ederim.", false, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reviews");
            migrationBuilder.DropTable(
                name: "LessonProgresses");
            migrationBuilder.DropTable(
                name: "Enrollments");
            migrationBuilder.DropTable(
                name: "Lessons");
            migrationBuilder.DropTable(
                name: "Courses");
            migrationBuilder.DropTable(
                name: "ContactMessages");
            migrationBuilder.DropTable(
                name: "Announcements");
            migrationBuilder.DropTable(
                name: "Categories");
            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
