using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineCourseSelectionSystem.Data;
using OnlineCourseSelectionSystem.Models;

namespace OnlineCourseSelectionSystem.Pages.Courses;

[Authorize(Roles = "Teacher")]
public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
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
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        var course = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == Course.Id && c.TeacherId == userId);

        if (course == null)
        {
            return NotFound();
        }

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();

        TempData["Success"] = "课程删除成功！";
        return RedirectToPage("./Index");
    }
}