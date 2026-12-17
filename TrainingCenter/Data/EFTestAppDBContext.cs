using Microsoft.EntityFrameworkCore;
using TrainingCenter.Entities;
using System;

namespace TrainingCenter.Data
{
    public partial class EFTestAppDBContext:DbContext
    {
        public EFTestAppDBContext(DbContextOptions<EFTestAppDBContext> ConnectionsOptions): base(ConnectionsOptions)
        {

        }

        //Course entity'sini courses tablosu ile bağla
        public virtual DbSet<Course> Courses { set; get; }
        public virtual DbSet<Enrollment> Enrollments { set; get; }
        public virtual DbSet<Instructor> Instructors { set; get; }
        public virtual DbSet<Student> Students { set; get; }
        public virtual DbSet<StudentProfile> StudentProfiles { set; get; }


        //her tabloyu tüm özelliklerini tanımla

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //tabloların tüm özelliklerini EF'ye söyle ki kafasına göre uydurmasın.
            modelBuilder.Entity<Course>(entity =>
            {
                //Mesela InstructorID diye bir index'in olduğunu 
                entity.HasIndex(e => e.InstructorId, "IX_Courses_InstructorId");


                entity.HasIndex(e => e.Status, "IX_Courses_Status");


          
                entity.HasIndex(e => e.Code, "UQ_Courses_Code")
                      .IsUnique();


                entity.Property(e => e.Code)
                      .HasMaxLength(30);


                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("(getdate())")
                      .HasColumnType("datetime");


                entity.Property(e => e.Description)
                      .HasMaxLength(500);


                entity.Property(e => e.Level)
                      .HasMaxLength(30);


                entity.Property(e => e.Price)
                      .HasColumnType("decimal(10, 2)");


                entity.Property(e => e.PublishedAt)
                      .HasColumnType("datetime");


                entity.Property(e => e.Status)
                      .HasMaxLength(20);


                entity.Property(e => e.Title)
                      .HasMaxLength(150);


                
                entity.HasOne(d => d.Instructor)
                      .WithMany(p => p.Courses)
                      .HasForeignKey(d => d.InstructorId)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK_Courses_Instructors");
            });



            modelBuilder.Entity<Enrollment>(entity =>
            {
               
                entity.HasIndex(e => e.CourseId, "IX_Enrollments_CourseId");
                entity.HasIndex(e => e.Status, "IX_Enrollments_Status");
                entity.HasIndex(e => e.StudentId, "IX_Enrollments_StudentId");


        
                entity.HasIndex(e => new { e.StudentId, e.CourseId },
                                "UQ_Enrollments_StudentId_CourseId")
                      .IsUnique();


                entity.Property(e => e.CompletionDate)
                      .HasColumnType("datetime");


                entity.Property(e => e.EnrollmentDate)
                      .HasDefaultValueSql("(getdate())")
                      .HasColumnType("datetime");


                entity.Property(e => e.FinalGrade)
                      .HasColumnType("decimal(5, 2)");


                entity.Property(e => e.ProgressPercent)
                      .HasColumnType("decimal(5, 2)");


                entity.Property(e => e.Status)
                      .HasMaxLength(20);


                entity.HasOne(d => d.Course)
                      .WithMany(p => p.Enrollments)
                      .HasForeignKey(d => d.CourseId)
                      .HasConstraintName("FK_Enrollments_Courses");


                // Many enrollments belong to one student
                entity.HasOne(d => d.Student)
                      .WithMany(p => p.Enrollments)
                      .HasForeignKey(d => d.StudentId)
                      .HasConstraintName("FK_Enrollments_Students");
            });


            modelBuilder.Entity<Instructor>(entity =>
            {
                
                entity.HasIndex(e => e.ManagerId, "IX_Instructors_ManagerId");


               
                entity.HasIndex(e => e.Email, "UQ_Instructors_Email")
                      .IsUnique();


                entity.Property(e => e.Email).HasMaxLength(150);
                entity.Property(e => e.FirstName).HasMaxLength(50);


               
                entity.Property(e => e.IsActive)
                      .HasDefaultValue(true);


                entity.Property(e => e.LastName).HasMaxLength(50);


                entity.Property(e => e.Salary)
                      .HasColumnType("decimal(10, 2)");


                entity.HasOne(d => d.Manager)
                      .WithMany(p => p.InverseManager)
                      .HasForeignKey(d => d.ManagerId)
                      .HasConstraintName("FK_Instructors_Manager");
            });



            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasIndex(e => e.Status, "IX_Students_Status");


 
                entity.HasIndex(e => e.Email, "UQ_Students_Email")
                      .IsUnique();


                entity.Property(e => e.Email).HasMaxLength(150);
                entity.Property(e => e.FirstName).HasMaxLength(50);
                entity.Property(e => e.LastName).HasMaxLength(50);
                entity.Property(e => e.PhoneNumber).HasMaxLength(30);


                // Registration date defaults to now
                entity.Property(e => e.RegisteredAt)
                      .HasDefaultValueSql("(getdate())")
                      .HasColumnType("datetime");


                entity.Property(e => e.Status).HasMaxLength(20);
            });


            modelBuilder.Entity<StudentProfile>(entity =>
            {
                // Primary key = StudentId
                entity.HasKey(e => e.StudentId);


                // Not auto increment
                entity.Property(e => e.StudentId)
                      .ValueGeneratedNever();


                entity.Property(e => e.Address).HasMaxLength(200);
                entity.Property(e => e.Bio).HasMaxLength(500);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.Country).HasMaxLength(100);
                entity.Property(e => e.LinkedInUrl).HasMaxLength(200);


                // One Student has one Profile
                entity.HasOne(d => d.Student)
                      .WithOne(p => p.StudentProfile)
                      .HasForeignKey<StudentProfile>(d => d.StudentId)
                      .HasConstraintName("FK_StudentProfiles_Students");
            });


    
            OnModelCreatingPartial(modelBuilder);
        }


        // Can be implemented in another file
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }



}
