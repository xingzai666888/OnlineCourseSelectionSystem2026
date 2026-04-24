using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace OnlineCourseSelectionSystem.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(50)]
    [Display(Name = "姓名")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Display(Name = "角色")]
    public UserRole Role { get; set; }

    [Display(Name = "创建时间")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Course> TeachingCourses { get; set; } = new List<Course>();
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

public enum UserRole
{
    [Display(Name = "老师")]
    Teacher,
    [Display(Name = "学生")]
    Student
}

public enum EnrollmentStatus
{
    [Display(Name = "成功")]
    Success,
    [Display(Name = "等待")]
    Pending,
    [Display(Name = "已退")]
    Dropped
}