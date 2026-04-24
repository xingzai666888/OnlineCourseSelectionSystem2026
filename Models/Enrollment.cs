using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineCourseSelectionSystem.Models;

public class Enrollment
{
    public int Id { get; set; }

    [Required]
    public string StudentId { get; set; } = string.Empty;

    [ForeignKey("StudentId")]
    public ApplicationUser? Student { get; set; }

    [Required]
    public int CourseId { get; set; }

    [ForeignKey("CourseId")]
    public Course? Course { get; set; }

    [Display(Name = "选课时间")]
    public DateTime EnrollTime { get; set; } = DateTime.Now;

    [Display(Name = "选课状态")]
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Success;
}