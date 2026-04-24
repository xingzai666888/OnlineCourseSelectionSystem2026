using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineCourseSelectionSystem.Data;
using OnlineCourseSelectionSystem.Models;

namespace OnlineCourseSelectionSystem.Pages.Courses;

[Authorize(Roles = "Teacher")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Course Course { get; set; } = new();

    public IActionResult OnGet()
    {
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        Course.TeacherId = userId ?? "";
        Course.CreatedAt = DateTime.Now;

        _context.Courses.Add(Course);
        await _context.SaveChangesAsync();

        TempData["Success"] = "课程创建成功！";
        return RedirectToPage("./Index");
    }
}