using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UpSkill.Web.Models;

namespace UpSkill.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<ClassStudent> ClassStudents { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<ClassRoom> ClassRooms { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<InstructorProfile> InstructorProfiles { get; set; }
        public DbSet<InstructorAssistant> InstructorAssistants { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<LiveSession> LiveSessions { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // --- 1. Global Query Filters ---
            builder.Entity<InstructorProfile>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<InstructorAssistant>().HasQueryFilter(ia => !ia.IsDeleted);
            builder.Entity<Student>().HasQueryFilter(s => !s.IsDeleted);
            builder.Entity<Category>().HasQueryFilter(c => !c.IsDeleted);
            builder.Entity<Course>().HasQueryFilter(c => !c.IsDeleted);
            builder.Entity<Lesson>().HasQueryFilter(l => !l.IsDeleted);

            // --- 2. حل مشكلة ClassStudents (المشكلة الأخيرة) ---
            builder.Entity<ClassStudent>()
                .HasOne(cs => cs.ClassRoom)
                .WithMany(cr => cr.Students)
                .HasForeignKey(cs => cs.ClassRoomId)
                .OnDelete(DeleteBehavior.Restrict); // تغيير من Cascade لـ Restrict

            // --- 3. حل مشكلة InstructorAssistant و Self-Referencing ---
            builder.Entity<InstructorAssistant>()
                .HasOne(ia => ia.User)
                .WithMany()
                .HasForeignKey(ia => ia.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Mentor)
                .WithMany(u => u.Assistants)
                .HasForeignKey(u => u.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- 4. Reviews Mapping ---
            builder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.ReviewsWritten)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Review>()
                .HasOne(r => r.Instructor)
                .WithMany(u => u.ReviewsReceived)
                .HasForeignKey(r => r.InstructorId)
                .OnDelete(DeleteBehavior.NoAction);

            // --- 5. Community (Posts & Comments) ---
            builder.Entity<Post>()
                .HasOne(p => p.ClassRoom)
                .WithMany(c => c.Posts)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Post>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- 6. Enrollments & Profiles ---
            builder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.StudentProfile)
                .WithOne(s => s.User)
                .HasForeignKey<Student>(s => s.UserId);

            builder.Entity<ClassStudent>().HasKey(cs => cs.Id);
        }
    }
}