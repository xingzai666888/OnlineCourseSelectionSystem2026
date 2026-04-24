using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineCourseSelectionSystem.Models;

public class Course
{
    public int Id { get; set; }

    [Required(ErrorMessage = "课程名称不能为空")]
    [StringLength(100)]
    [Display(Name = "课程名称")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "课程描述")]
    public string? Description { get; set; }

    [Range(0.5, 10, ErrorMessage = "学分必须在0.5-10之间")]
    [Display(Name = "学分")]
    public double Credits { get; set; } = 3.0;

    [StringLength(100)]
    [Display(Name = "上课时间")]
    public string? Schedule { get; set; }

    [StringLength(100)]
    [Display(Name = "上课地点")]
    public string? Location { get; set; }

    [Display(Name = "课程容量")]
    public int Capacity { get; set; } = 30;

    [Display(Name = "已选人数")]
    public int EnrolledCount { get; set; } = 0;

    [Display(Name = "创建时间")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Required]
    public string TeacherId { get; set; } = string.Empty;

    [ForeignKey("TeacherId")]
    public ApplicationUser? Teacher { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    [NotMapped]
    public bool IsFull => EnrolledCount >= Capacity;
}