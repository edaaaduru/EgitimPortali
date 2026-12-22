using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Models
{
    // IdentityDbContext: AspNetUsers, AspNetRoles, AspNetUserRoles... tablolarını otomatik ekler
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<LessonProgress> LessonProgresses { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Identity tabloları (base çağrısı mutlaka ilk satırda olmalı)
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Course>().Property(c => c.Price).HasPrecision(18, 2);

            // Kategori silinince kurslar silinmesin (önce kurslar taşınmalı)
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Category).WithMany(k => k.Courses)
                .HasForeignKey(c => c.CategoryId).OnDelete(DeleteBehavior.Restrict);

            // Eğitmen silinince kurslar silinmesin
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Instructor).WithMany(u => u.Courses)
                .HasForeignKey(c => c.InstructorId).OnDelete(DeleteBehavior.Restrict);

            // Kurs silinince dersleri, kayıtları ve yorumları da silinsin
            modelBuilder.Entity<Lesson>()
                .HasOne(l => l.Course).WithMany(c => c.Lessons)
                .HasForeignKey(l => l.CourseId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course).WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.User).WithMany(u => u.Enrollments)
                .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Enrollment>()
                .HasIndex(e => new { e.UserId, e.CourseId }).IsUnique();

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Course).WithMany(c => c.Reviews)
                .HasForeignKey(r => r.CourseId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Review>()
                .HasOne(r => r.User).WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Restrict);

            // Ders silinince ilerleme kayıtları da silinsin
            modelBuilder.Entity<LessonProgress>()
                .HasOne(p => p.Lesson).WithMany(l => l.Progresses)
                .HasForeignKey(p => p.LessonId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<LessonProgress>()
                .HasOne(p => p.User).WithMany()
                .HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<LessonProgress>()
                .HasIndex(p => new { p.UserId, p.LessonId }).IsUnique();

            modelBuilder.Seed();
            modelBuilder.SeedSampleStudents();
        }
    }
}
