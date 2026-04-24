using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineCourseSelectionSystem.Data;
using OnlineCourseSelectionSystem.Models;

namespace OnlineCourseSelectionSystem.Pages.Courses;

[Authorize(Roles = "Teacher")]
public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public Course Course { get; set; } = new();
    public string TeacherName { get; set; } = string.Empty;
    public string TeacherEmail { get; set; } = string.Empty;
    public IList<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        Course = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == id && c.TeacherId == userId);

        if (Course == null)
        {
            return NotFound();
        }

        var teacher = await _context.Users.FirstOrDefaultAsync(u => u.Id == Course.TeacherId);
        if (teacher != null)
        {
            TeacherName = teacher.Name;
            TeacherEmail = teacher.Email;
        }

        Enrollments = await _context.Enrollments
            .Where(e => e.CourseId == id && e.Status == EnrollmentStatus.Success)
            .Include(e => e.Student)
            .OrderBy(e => e.EnrollTime)
            .ToListAsync();

        return Page();
    }
}