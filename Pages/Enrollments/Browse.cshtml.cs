using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineCourseSelectionSystem.Data;
using OnlineCourseSelectionSystem.Models;

namespace OnlineCourseSelectionSystem.Pages.Enrollments;

[Authorize(Roles = "Student")]
public class BrowseModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public BrowseModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Course> Courses { get; set; } = new List<Course>();
    public IList<int> EnrolledCourseIds { get; set; } = new List<int>();

    public async Task OnGetAsync()
    {
        var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        Courses = await _context.Courses
            .Include(c => c.Teacher)
            .OrderBy(c => c.Name)
            .ToListAsync();

        var enrollments = await _context.Enrollments
            .Where(e => e.StudentId == studentId && e.Status == EnrollmentStatus.Success)
            .ToListAsync();

        EnrolledCourseIds = enrollments.Select(e => e.CourseId).ToList();
    }

    public async Task<IActionResult> OnPostEnrollAsync(int courseId)
    {
        var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var existing = await _context.Enrollments
            .AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);

        if (existing)
        {
            TempData["Error"] = "您已经选过这门课程了！";
            return RedirectToPage();
        }

        var course = await _context.Courses.FindAsync(courseId);
        if (course == null)
        {
            return NotFound();
        }

        if (course.IsFull)
        {
            TempData["Error"] = "课程已达到容量上限！";
            return RedirectToPage();
        }

        var enrollment = new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrollTime = DateTime.Now,
            Status = EnrollmentStatus.Success
        };

        _context.Enrollments.Add(enrollment);
        course.EnrolledCount++;
        
        await _context.SaveChangesAsync();

        TempData["Success"] = "选课成功！";
        return RedirectToPage();
    }
}