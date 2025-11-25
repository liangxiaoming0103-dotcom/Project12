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
    public class CourseInstModel : PageModel
    {
        private readonly COMP3920_G3_Project10.Models.Project10Context _context;

        public CourseInstModel(COMP3920_G3_Project10.Models.Project10Context context)
        {
            _context = context;
            // 在构造函数中初始化所有字符串属性
            CurrentSort = string.Empty;
            CurrentFilter = string.Empty;
            CourseIdSort = string.Empty;
            CourseNameSort = string.Empty;
            FirstNameSort = string.Empty;
        }

        public string CurrentSort { get; set; }
        public string CurrentFilter { get; set; }
        public string CourseIdSort { get; set; }
        public string CourseNameSort { get; set; }
        public string FirstNameSort { get; set; }

        public PageList<CourseInstructorVM> CourseInstructors { get; set; }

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
                    InstructorId = c.InstructorId,
                    FirstName = c.Instructor.FirstName,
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