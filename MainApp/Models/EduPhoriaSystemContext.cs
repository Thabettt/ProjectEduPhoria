using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MainApp.Models;

namespace MainApp.Models
{
    public partial class EduPhoriaSystemContext : DbContext
    {
        public EduPhoriaSystemContext()
        {
        }

        public EduPhoriaSystemContext(DbContextOptions<EduPhoriaSystemContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Module> Modules { get; set; }
        public virtual DbSet<Course> Course { get; set; }
        public virtual DbSet<Learner> Learners { get; set; } // Add this line

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?Linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
            => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=EduPhoriaSystem;Trusted_Connection=True;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Module>(entity =>
            {
                entity.HasKey(e => new { e.ModuleId, e.CourseId }).HasName("PK__Modules__47E6A09F3F1F3B32");

                entity.Property(e => e.ModuleId)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("ModuleID");
                entity.Property(e => e.CourseId).HasColumnName("CourseID");
                entity.Property(e => e.ContentUrl)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("contentURL");
                entity.Property(e => e.Difficulty).HasColumnName("difficulty");
                entity.Property(e => e.Title)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.HasOne(d => d.Course)
                    .WithMany(p => p.Modules)
                    .HasForeignKey(d => d.CourseId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Modules__CourseID");
            });

            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.CourseId).HasName("PK__Courses__C92D7187");

                entity.Property(e => e.CourseId).HasColumnName("CourseID");
                entity.Property(e => e.Title)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Title");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
        public DbSet<MainApp.Models.CourseEnrollment> CourseEnrollment { get; set; } = default!;
    }
}