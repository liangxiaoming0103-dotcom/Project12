using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using COMP3920_G3_Project10.Models;

namespace COMP3920_G3_Project10.Pages.Instructors
{
    public class DeleteModel : PageModel
    {
        private readonly Project10Context _context;

        public DeleteModel(Project10Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Instructor Instructor { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (id == null || _context.Instructors == null)
            {
                return NotFound();
            }

            var instructor = await _context.Instructors.FirstOrDefaultAsync(m => m.InstructorId == id);

            if (instructor == null)
            {
                return NotFound();
            }
            else
            {
                Instructor = instructor;
            }
            return Page();
        }


        public async Task<IActionResult> OnPostAsync()
        {
            if (Instructor?.InstructorId == null)
            {
                return NotFound();
            }

            var instructor = await _context.Instructors
                .Include(i => i.Courses)
                .FirstOrDefaultAsync(i => i.InstructorId == Instructor.InstructorId);

            if (instructor == null)
            {
                return NotFound();
            }

            if (instructor.Courses.Any())
            {
                ModelState.AddModelError(string.Empty, "无法删除该讲师，因为有关联的课程。请先处理这些课程。");
                return Page();
            }

            _context.Instructors.Remove(instructor);
            await _context.SaveChangesAsync();
            return RedirectToPage("/Instructors/Instructors");
        }

    }
}