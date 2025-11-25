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
    public class InstSumModel : PageModel
    {
        private readonly COMP3920_G3_Project10.Models.Project10Context _context;

        public InstSumModel(COMP3920_G3_Project10.Models.Project10Context context)
        {
            _context = context;
        }

        // 添加这些缺失的属性
        public string CurrentSort { get; set; } = string.Empty;
        public string CurrentFilter { get; set; } = string.Empty;
        public string FirstNameSort { get; set; } = string.Empty;
        public string CoursesNumSort { get; set; } = string.Empty;

        public PageList<InstructorSummaryVM> InstructorSummaries { get; set; } = default!;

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

            // 设置排序参数
            FirstNameSort = String.IsNullOrEmpty(sortOrder) ? "firstName_desc" : "FirstName";
            CoursesNumSort = sortOrder == "CoursesNum" ? "coursesNum_desc" : "CoursesNum";

            IQueryable<InstructorSummaryVM> instSumIQ = _context.Instructors
                .Select(i => new InstructorSummaryVM
                {
                    FirstName = i.FirstName,
                    CoursesNum = i.Courses.Count
                });

            if (!String.IsNullOrEmpty(searchString))
            {
                instSumIQ = instSumIQ.Where(s => s.FirstName.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "firstName_desc":
                    instSumIQ = instSumIQ.OrderByDescending(s => s.FirstName);
                    break;
                case "FirstName":
                    instSumIQ = instSumIQ.OrderBy(s => s.FirstName);
                    break;
                case "coursesNum_desc":
                    instSumIQ = instSumIQ.OrderByDescending(s => s.CoursesNum);
                    break;
                case "CoursesNum":
                    instSumIQ = instSumIQ.OrderBy(s => s.CoursesNum);
                    break;
                default:
                    instSumIQ = instSumIQ.OrderBy(s => s.FirstName);
                    break;
            }

            int pageSize = 10;
            InstructorSummaries = await PageList<InstructorSummaryVM>.CreateAsync(
                instSumIQ.AsNoTracking(), pageIndex ?? 1, pageSize);
        }
    }

    public class InstructorSummaryVM
    {
        public string FirstName { get; set; } = null!;
        public int CoursesNum { get; set; }
    }
}