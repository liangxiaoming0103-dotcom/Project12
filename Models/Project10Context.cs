using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace COMP3920_G3_Project10.Models;

/// <summary>
/// Project10Context 是一个继承自 DbContext 的类，用于管理数据库上下文
/// </summary>
public partial class Project10Context : DbContext
{
    /// <summary>
    /// 默认构造函数
    /// </summary>
    public Project10Context()
    {
    }

    /// <summary>
    /// 带参数的构造函数，允许传入 DbContextOptions
    /// </summary>
    /// <param name="options">DbContext 的配置选项</param>
    public Project10Context(DbContextOptions<Project10Context> options)
        : base(options)
    {
    }

    /// <summary>
    /// 课程表的数据库集合
    /// </summary>
    public virtual DbSet<Course> Courses { get; set; }

    /// <summary>
    /// 讲师表的数据库集合
    /// </summary>
    public virtual DbSet<Instructor> Instructors { get; set; }

    /// <summary>
    /// 注册表的数据库集合
    /// </summary>
    public virtual DbSet<Registration> Registrations { get; set; }

    /// <summary>
    /// 学生表的数据库集合
    /// </summary>
    public virtual DbSet<Student> Students { get; set; }

    /// <summary>
    /// 重写 OnModelCreating 方法，用于配置实体模型
    /// </summary>
    /// <param name="modelBuilder">ModelBuilder 实例，用于构建实体模型</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 配置 Course 实体
        modelBuilder.Entity<Course>(entity =>
        {
            entity.Property(e => e.CourseId).HasColumnName("Course_ID");
            entity.Property(e => e.CourseDescription).HasColumnName("Course_Description");
            entity.Property(e => e.CourseName).HasColumnName("Course_Name");
            entity.Property(e => e.InstructorId).HasColumnName("Instructor_ID");

            // 配置 Course 与 Instructor 的关系
            entity.HasOne(d => d.Instructor).WithMany(p => p.Courses)
                .HasForeignKey(d => d.InstructorId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        // 配置 Instructor 实体
        modelBuilder.Entity<Instructor>(entity =>
        {
            entity.Property(e => e.InstructorId).HasColumnName("Instructor_ID");
            entity.Property(e => e.FirstName).HasColumnName("First_Name");
            entity.Property(e => e.LastName).HasColumnName("Last_Name");
        });

        // 配置 Registration 实体
        modelBuilder.Entity<Registration>(entity =>
        {
            entity.ToTable("Registration");

            entity.Property(e => e.RegistrationId).HasColumnName("Registration_ID");
            entity.Property(e => e.CourseId).HasColumnName("Course_ID");
            entity.Property(e => e.FinalGrade).HasColumnName("Final_Grade");
            entity.Property(e => e.StudentId).HasColumnName("Student_ID");

            // 配置 Registration 与 Course 的关系
            entity.HasOne(d => d.Course).WithMany(p => p.Registrations)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            // 配置 Registration 与 Student 的关系
            entity.HasOne(d => d.Student).WithMany(p => p.Registrations)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        // 配置 Student 实体
        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Student");

            entity.Property(e => e.StudentId).HasColumnName("Student_ID");
            entity.Property(e => e.FirstName).HasColumnName("First_Name");
            entity.Property(e => e.LastName).HasColumnName("Last_Name");
        });

        // 调用部分方法 OnModelCreatingPartial
        OnModelCreatingPartial(modelBuilder);
    }

    /// <summary>
    /// 部分方法，用于扩展 OnModelCreating 的功能
    /// </summary>
    /// <param name="modelBuilder">ModelBuilder 实例</param>
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
