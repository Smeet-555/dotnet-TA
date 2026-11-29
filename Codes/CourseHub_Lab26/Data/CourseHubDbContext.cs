using Microsoft.EntityFrameworkCore;
using CourseHub.Lab26.Models;

namespace CourseHub.Lab26.Data
{
    // Lab 15: DTOs and AutoMapper - Separate project with CourseHub_Lab14 database
    public class CourseHubDbContext : DbContext
    {
        public CourseHubDbContext(DbContextOptions<CourseHubDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Assignment> Assignments { get; set; } = null!;
        public DbSet<Submission> Submissions { get; set; } = null!;
        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Role entity
            modelBuilder.Entity<Role>()
                .ToTable("Roles")
                .HasKey(e => e.RoleId);
            modelBuilder.Entity<Role>()
                .Property(e => e.RoleName)
                .IsRequired()
                .HasMaxLength(50);
            modelBuilder.Entity<Role>()
                .HasIndex(r => r.RoleName)
                .IsUnique();

            // Configure User entity
            modelBuilder.Entity<User>()
                .ToTable("Users")
                .HasKey(e => e.UserId);
            modelBuilder.Entity<User>()
                .Property(e => e.RoleId)
                .IsRequired();
            modelBuilder.Entity<User>()
                .Property(e => e.FullName)
                .IsRequired()
                .HasMaxLength(100);
            modelBuilder.Entity<User>()
                .Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(150);
            modelBuilder.Entity<User>()
                .Property(e => e.PasswordHash)
                .IsRequired();
            modelBuilder.Entity<User>()
                .Property(e => e.ProfilePicturePath)
                .HasMaxLength(500);
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            modelBuilder.Entity<User>()
                .Property(e => e.IsActive)
                .HasDefaultValue(true);
            modelBuilder.Entity<User>()
                .Property(e => e.IsDeleted)
                .HasDefaultValue(false);
            modelBuilder.Entity<User>()
                .Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            // Configure Course entity
            modelBuilder.Entity<Course>()
                .ToTable("Courses")
                .HasKey(e => e.CourseId);
            modelBuilder.Entity<Course>()
                .Property(e => e.CourseCode)
                .IsRequired()
                .HasMaxLength(20);
            modelBuilder.Entity<Course>()
                .Property(e => e.CourseTitle)
                .IsRequired()
                .HasMaxLength(150);
            modelBuilder.Entity<Course>()
                .Property(e => e.FacultyId)
                .IsRequired();
            modelBuilder.Entity<Course>()
                .HasIndex(c => c.CourseCode)
                .IsUnique();
            modelBuilder.Entity<Course>()
                .Property(e => e.Credits)
                .HasDefaultValue(3);
            modelBuilder.Entity<Course>()
                .Property(e => e.IsDeleted)
                .HasDefaultValue(false);
            modelBuilder.Entity<Course>()
                .Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
            modelBuilder.Entity<Course>()
                .ToTable(t => t.HasCheckConstraint("CK_Courses_Credits", "Credits BETWEEN 1 AND 6"));

            // Configure Assignment entity
            modelBuilder.Entity<Assignment>()
                .ToTable("Assignments")
                .HasKey(e => e.AssignmentId);
            modelBuilder.Entity<Assignment>()
                .Property(e => e.CourseId)
                .IsRequired();
            modelBuilder.Entity<Assignment>()
                .Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);
            modelBuilder.Entity<Assignment>()
                .Property(e => e.CreatedBy)
                .IsRequired();
            modelBuilder.Entity<Assignment>()
                .Property(e => e.MaxMarks)
                .HasDefaultValue(100);
            modelBuilder.Entity<Assignment>()
                .Property(e => e.IsDeleted)
                .HasDefaultValue(false);
            modelBuilder.Entity<Assignment>()
                .Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
            modelBuilder.Entity<Assignment>()
                .ToTable(t => t.HasCheckConstraint("CK_Assignments_MaxMarks", "MaxMarks > 0"));

            // Configure Submission entity
            modelBuilder.Entity<Submission>()
                .ToTable("Submissions")
                .HasKey(e => e.SubmissionId);
            modelBuilder.Entity<Submission>()
                .Property(e => e.AssignmentId)
                .IsRequired();
            modelBuilder.Entity<Submission>()
                .Property(e => e.StudentId)
                .IsRequired();
            modelBuilder.Entity<Submission>()
                .Property(e => e.FilePath)
                .IsRequired()
                .HasMaxLength(500);
            modelBuilder.Entity<Submission>()
                .Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(50);
            modelBuilder.Entity<Submission>()
                .HasIndex(s => new { s.AssignmentId, s.StudentId })
                .IsUnique();
            modelBuilder.Entity<Submission>()
                .Property(e => e.Status)
                .HasDefaultValue("Submitted");
            modelBuilder.Entity<Submission>()
                .Property(e => e.IsDeleted)
                .HasDefaultValue(false);
            modelBuilder.Entity<Submission>()
                .Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
            modelBuilder.Entity<Submission>()
                .ToTable(t => t.HasCheckConstraint("CK_Submissions_Status", "Status IN ('Pending', 'Submitted', 'Graded', 'Late')"));

            // Relationship 1: Roles → Users (One-to-many)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relationship 2: Users → Courses via FacultyId (One-to-many)
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Faculty)
                .WithMany(u => u.FacultyCourses)
                .HasForeignKey(c => c.FacultyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relationship 3: Users → Courses via CreatedBy (One-to-many, optional)
            modelBuilder.Entity<Course>()
                .HasOne(c => c.CreatedByUser)
                .WithMany(u => u.CreatedCourses)
                .HasForeignKey(c => c.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Relationship 4: Users → Courses via UpdatedBy (One-to-many, optional)
            modelBuilder.Entity<Course>()
                .HasOne(c => c.UpdatedByUser)
                .WithMany(u => u.UpdatedCourses)
                .HasForeignKey(c => c.UpdatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Relationship 5: Courses → Assignments (One-to-many)
            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Course)
                .WithMany(c => c.Assignments)
                .HasForeignKey(a => a.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relationship 6: Users → Assignments via CreatedBy (One-to-many)
            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.CreatedByUser)
                .WithMany(u => u.CreatedAssignments)
                .HasForeignKey(a => a.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Relationship 7: Users → Assignments via UpdatedBy (One-to-many, optional)
            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.UpdatedByUser)
                .WithMany(u => u.UpdatedAssignments)
                .HasForeignKey(a => a.UpdatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Relationship 8: Assignments → Submissions (One-to-many)
            modelBuilder.Entity<Submission>()
                .HasOne(s => s.Assignment)
                .WithMany(a => a.Submissions)
                .HasForeignKey(s => s.AssignmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relationship 9: Users → Submissions via StudentId (One-to-many)
            modelBuilder.Entity<Submission>()
                .HasOne(s => s.Student)
                .WithMany(u => u.StudentSubmissions)
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relationship 10: Users → Submissions via GradedBy (One-to-many, optional)
            modelBuilder.Entity<Submission>()
                .HasOne(s => s.GradedByUser)
                .WithMany(u => u.GradedSubmissions)
                .HasForeignKey(s => s.GradedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure RefreshToken entity (Lab 22)
            modelBuilder.Entity<RefreshToken>()
                .ToTable("RefreshTokens")
                .HasKey(e => e.RefreshTokenId);
            modelBuilder.Entity<RefreshToken>()
                .Property(e => e.UserId)
                .IsRequired();
            modelBuilder.Entity<RefreshToken>()
                .Property(e => e.TokenHash)
                .IsRequired()
                .HasMaxLength(256);
            modelBuilder.Entity<RefreshToken>()
                .HasIndex(e => e.TokenHash);
            modelBuilder.Entity<RefreshToken>()
                .Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
            modelBuilder.Entity<RefreshToken>()
                .Property(e => e.ExpiresAt)
                .IsRequired();
            modelBuilder.Entity<RefreshToken>()
                .Property(e => e.ReplacedByTokenHash)
                .HasMaxLength(256);
            modelBuilder.Entity<RefreshToken>()
                .Ignore(e => e.IsRevoked)
                .Ignore(e => e.IsExpired)
                .Ignore(e => e.IsActive);

            // Relationship 11: Users → RefreshTokens (One-to-many)
            modelBuilder.Entity<RefreshToken>()
                .HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Lab 8 Task 1: Seed data using HasData()
            // Seed Roles (3 records)
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Faculty" },
                new Role { RoleId = 3, RoleName = "Student" }
            );

            // Seed Users (4 records)
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, RoleId = 1, FullName = "Lab Admin", Email = "admin@coursehub.local", PasswordHash = "LAB8_ADMIN_HASH_PLACEHOLDER", ProfilePicturePath = null, IsActive = true, IsDeleted = false, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = null },
                new User { UserId = 2, RoleId = 2, FullName = "Lab Faculty", Email = "faculty@coursehub.local", PasswordHash = "LAB8_FACULTY_HASH_PLACEHOLDER", ProfilePicturePath = null, IsActive = true, IsDeleted = false, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = null },
                new User { UserId = 3, RoleId = 3, FullName = "Student One", Email = "student1@coursehub.local", PasswordHash = "LAB8_STUDENT1_HASH_PLACEHOLDER", ProfilePicturePath = null, IsActive = true, IsDeleted = false, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = null },
                new User { UserId = 4, RoleId = 3, FullName = "Student Two", Email = "student2@coursehub.local", PasswordHash = "LAB8_STUDENT2_HASH_PLACEHOLDER", ProfilePicturePath = null, IsActive = true, IsDeleted = false, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = null }
            );

            // Seed Courses (2 records)
            modelBuilder.Entity<Course>().HasData(
                new Course { CourseId = 1, CourseCode = "2401CS521", CourseTitle = "Building RESTful APIs with ASP.NET Core", FacultyId = 2, Credits = 3, IsDeleted = false, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = null, CreatedBy = 2, UpdatedBy = null },
                new Course { CourseId = 2, CourseCode = "2401CS301", CourseTitle = "Data Structures", FacultyId = 2, Credits = 3, IsDeleted = false, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = null, CreatedBy = 2, UpdatedBy = null }
            );
        }
    }
}
