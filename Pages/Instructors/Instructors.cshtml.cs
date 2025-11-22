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
    /// <summary>
    /// 课程页面模型类，继承自PageModel，用于处理课程相关的页面逻辑
    /// </summary>
    public class InstructorsModel : PageModel
    {
        private readonly COMP3920_G3_Project10.Models.Project10Context _context;
        /// <summary>
        /// 构造函数，注入数据库上下文
        /// </summary>
        /// <param name="context">数据库上下文实例</param>
        public InstructorsModel(COMP3920_G3_Project10.Models.Project10Context context)
        {
            _context = context;
        }
        /// <summary>
        /// 用于控制升序排序的静态属性
        /// </summary>
        private static Boolean AscSort { get; set; } = true;

        /// <summary>
        /// 用于记录上一次排序顺序的静态属性
        /// </summary>
        private static string lastSortOrder { get; set; } = "";

        /// <summary>
        /// 分页课程列表属性
        /// </summary>
        public PageList<Instructor> Instructors { get; set; } = default!;


        public async Task OnGetAsync(string sortOrder, string searchString, int? pageIndex)
        {
            // If the sort order is the same as the last one, reverse the sort order
            if (lastSortOrder == sortOrder)
            {
                AscSort = !AscSort;
            }
            else
            {
                lastSortOrder = sortOrder;
            }

            IQueryable<Instructor> instructorsIQ = from m in _context.Instructors select m;


            if (!string.IsNullOrEmpty(searchString))
            {
                instructorsIQ = instructorsIQ.Where(m => m.LastName.ToUpper().Contains(searchString.ToUpper()));
            }

            switch (sortOrder)
            {
                case "LastName":
                    if (AscSort)
                    {
                        instructorsIQ = instructorsIQ.OrderBy(m => m.LastName);
                    }
                    else
                    {
                        instructorsIQ = instructorsIQ.OrderByDescending(m => m.LastName);
                    }
                    break;
                default:
                    instructorsIQ = instructorsIQ.OrderBy(m => m.InstructorId);
                    break;
            }

            var pageSize = 10;

            Instructors = await PageList<Instructor>.CreateAsync(instructorsIQ.AsNoTracking(), pageIndex ?? 1, pageSize);
        }
    }
}