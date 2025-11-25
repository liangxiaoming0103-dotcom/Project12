using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using COMP3920_G3_Project10.Models;
using Microsoft.EntityFrameworkCore;

namespace COMP3920_G3_Project10.Pages
{
    public class CourseInstModel(COMP3920_G3_Project10.Models.Project10Context context) : PageModel
    {
        private readonly COMP3920_G3_Project10.Models.Project10Context _context = context;

        public string CurrentSort { get; set; } = string.Empty;
        public string CurrentFilter { get; set; } = string.Empty;
        public string CourseIdSort { get; set; } = string.Empty;
        public string CourseNameSort { get; set; } = string.Empty;
        public string FirstNameSort { get; set; } = string.Empty;

        public required PageList<CourseInstructorVM> CourseInstructors { get; set; }

        public async Task OnGetAsync(string sortOrder, string currentFilter, string searchString, int? pageIndex)
        {
            CurrentSort = sortOrder;
            
            if (searchString != null)
            {
                pageIndex = 1;
            }
            else
            {
                searchString = currentFilter;
            }
            
            CurrentFilter = searchString;

            CourseIdSort = String.IsNullOrEmpty(sortOrder) ? "courseId_desc" : "";
            CourseNameSort = sortOrder == "CourseName" ? "courseName_desc" : "CourseName";
            FirstNameSort = sortOrder == "FirstName" ? "firstName_desc" : "FirstName";

            IQueryable<CourseInstructorVM> courseInstIQ = _context.Courses
                .Include(c => c.Instructor)
                .Where(c => c.Instructor != null)
                .Select(c => new CourseInstructorVM
                {
                    CourseId = c.CourseId,
                    CourseName = c.CourseName,
                    Credits = c.Credits,
                    InstructorId = c.InstructorId!,
                    FirstName = c.Instructor!.FirstName,
                    Email = c.Instructor.Email
                });

            if (!String.IsNullOrEmpty(searchString))
            {
                courseInstIQ = courseInstIQ.Where(s => s.CourseName.Contains(searchString) || s.FirstName.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "courseId_desc":
                    courseInstIQ = courseInstIQ.OrderByDescending(s => s.CourseId);
                    break;
                case "CourseName":
                    courseInstIQ = courseInstIQ.OrderBy(s => s.CourseName);
                    break;
                case "courseName_desc":
                    courseInstIQ = courseInstIQ.OrderByDescending(s => s.CourseName);
                    break;
                case "FirstName":
                    courseInstIQ = courseInstIQ.OrderBy(s => s.FirstName);
                    break;
                case "firstName_desc":
                    courseInstIQ = courseInstIQ.OrderByDescending(s => s.FirstName);
                    break;
                default:
                    courseInstIQ = courseInstIQ.OrderBy(s => s.FirstName).ThenBy(s => s.CourseName);
                    break;
            }

            int pageSize = 10;
            CourseInstructors = await PageList<CourseInstructorVM>.CreateAsync(
                courseInstIQ.AsNoTracking(), pageIndex ?? 1, pageSize);
        }
    }

    public class CourseInstructorVM
    {
        public string CourseId { get; set; } = null!;
        public string CourseName { get; set; } = null!;
        public int Credits { get; set; }
        public string InstructorId { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}