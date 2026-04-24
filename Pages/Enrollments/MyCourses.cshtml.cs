using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineCourseSelectionSystem.Data;
using OnlineCourseSelectionSystem.Models;

namespace OnlineCourseSelectionSystem.Pages.Enrollments;

[Authorize(Roles = "Student")]
public class MyCoursesModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public MyCoursesModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public double TotalCredits { get; set; } = 0;

    public async Task OnGetAsync()
    {
        var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        Enrollments = await _context.Enrollments
            .Where(e => e.StudentId == studentId && e.Status == EnrollmentStatus.Success)
            .Include(e => e.Course)
            .Include(e => e.Course.Teacher)
            .OrderBy(e => e.Course.Name)
            .ToListAsync();

        TotalCredits = Enrollments.Sum(e => e.Course?.Credits ?? 0);
    }

    public async Task<IActionResult> OnPostDropAsync(int enrollmentId)
    {
        var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var enrollment = await _context.Enrollments
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == enrollmentId && e.StudentId == studentId);

        if (enrollment == null)
        {
            return NotFound();
        }

        enrollment.Status = EnrollmentStatus.Dropped;
        if (enrollment.Course != null)
        {
            enrollment.Course.EnrolledCount = Math.Max(0, enrollment.Course.EnrolledCount - 1);
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = "退课成功！";
        return RedirectToPage();
    }
}