using Microsoft.EntityFrameworkCore;
using FYP.API.Models.Entities;
using System;
using Microsoft.AspNetCore.Identity;
using FYP.API.Models.Enums;

namespace FYP.API.Data
{
    public class FYPDbContext(DbContextOptions<FYPDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Coordinator> Coordinators { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseOffering> CourseOfferings { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Meeting> Meetings { get; set; }
        public DbSet<StudentMeeting> StudentMeetings { get; set; }
        public DbSet<TaskEntity> Tasks { get; set; }
        public DbSet<TaskSubmission> TaskSubmissions { get; set; }
        public DbSet<StudentTask> StudentTasks { get; set; }
        public DbSet<MeetingAttentionRecord> AttentionRecords { get; set; }
        public DbSet<MeetingSession> MeetingSessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           
            // Existing relationship configurations
            modelBuilder.Entity<CourseOffering>()
                .HasOne(co => co.Teacher)
                .WithMany(t => t.CourseOfferings)
                .HasForeignKey(co => co.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CourseOffering>()
                .HasOne(co => co.Course)
                .WithMany(c => c.CourseOfferings)
                .HasForeignKey(co => co.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentMeeting>()
                .HasOne(sm => sm.Student)
                .WithMany()
                .HasForeignKey(sm => sm.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskSubmission>()
                .HasOne(ts => ts.Task)
                .WithMany(t => t.Submissions)
                .HasForeignKey(ts => ts.TaskId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskEntity>()
                .HasOne(t => t.CourseOffering)
                .WithMany()
                .HasForeignKey(t => t.CourseOfferingId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskEntity>()
                .HasOne(t => t.Teacher)
                .WithMany()
                .HasForeignKey(t => t.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}