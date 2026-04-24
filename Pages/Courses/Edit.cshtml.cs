using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineCourseSelectionSystem.Data;
using OnlineCourseSelectionSystem.Models;

namespace OnlineCourseSelectionSystem.Pages.Courses;

[Authorize(Roles = "Teacher")]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Course Course { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        Course = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == id && c.TeacherId == userId);

        if (Course == null)
        {
            return NotFound();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        var existingCourse = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == Course.Id && c.TeacherId == userId);

        if (existingCourse == null)
        {
            return NotFound();
        }

        existingCourse.Name = Course.Name;
        existingCourse.Description = Course.Description;
        existingCourse.Credits = Course.Credits;
        existingCourse.Capacity = Course.Capacity;
        existingCourse.Schedule = Course.Schedule;
        existingCourse.Location = Course.Location;

        await _context.SaveChangesAsync();

        TempData["Success"] = "课程更新成功！";
        return RedirectToPage("./Index");
    }
}