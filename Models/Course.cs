using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace COMP3920_G3_Project10.Models;

/// <summary>
/// 课程类，表示教育系统中的一个课程实体
/// 包含课程的基本信息和关联关系
/// </summary>
public partial class Course
{
    /// <summary>
    /// 课程ID，唯一标识一门课程
    /// </summary>
    [Required(ErrorMessage = "课程ID为必填项")]
    public string CourseId { get; set; } = null!;

    /// <summary>
    /// 课程名称，用于显示课程的名称
    /// </summary>
    [Required(ErrorMessage = "课程名称为必填项")]
    public string CourseName { get; set; } = null!;

    /// <summary>
    /// 课程描述，提供课程的详细信息
    /// </summary>
    [Required(ErrorMessage = "课程描述为必填项")]
    public string CourseDescription { get; set; } = null!;

    /// <summary>
    /// 学分，表示该课程的价值和难度
    /// </summary>
    [Required(ErrorMessage = "学分为必填项")]
    public int Credits { get; set; }

    /// <summary>
    /// 讲师ID，关联到负责该课程的讲师
    /// </summary>
    public string? InstructorId { get; set; }

    /// <summary>
    /// 讲师实体，与讲师表建立导航关系
    /// </summary>
    public virtual Instructor? Instructor { get; set; }

    /// <summary>
    /// 注册集合，存储所有选修该课程的学生注册信息
    /// </summary>
    public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
