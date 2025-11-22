using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using COMP3920_G3_Project10.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace COMP3920_G3_Project10.Pages.Courses
{
    public class EditModel : PageModel
    {
        private readonly COMP3920_G3_Project10.Models.Project10Context _context;

        public EditModel(COMP3920_G3_Project10.Models.Project10Context context)
        {
            _context = context;
        }

        public SelectList InstructorOptions { get; set; } = default!;

        [BindProperty]
        public Course Course { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses.FirstOrDefaultAsync(m => m.CourseId == id);

            if (course == null)
            {
                return NotFound();
            }
            else
            {
                Course = course;
            }

            var Instructors = await _context.Instructors
                .Select(i => new {i.InstructorId,FullName =$"{i.FirstName}{i.LastName}"})
                .ToListAsync();
                InstructorOptions = new SelectList(Instructors, "InstructorId", "FullName");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Course).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CourseExists(Course.CourseId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Courses");
        }

        private bool CourseExists(string id)
        {
            return _context.Courses?.Any(e => e.CourseId == id)?? false;
        }
    }
}
