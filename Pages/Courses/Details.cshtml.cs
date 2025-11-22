using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using COMP3920_G3_Project10.Models;
using Microsoft.EntityFrameworkCore;

namespace COMP3920_G3_Project10.Pages.Courses
{
    /// <summary>
    /// 课程详情页面的模型类，继承自PageModel
    /// </summary>
    public class DetailsModel : PageModel
    {
        /// <summary>
        /// 数据库上下文，用于与数据库交互
        /// </summary>
        private readonly COMP3920_G3_Project10.Models.Project10Context _context;

        /// <summary>
        /// 构造函数，注入数据库上下文
        /// </summary>
        /// <param name="context">数据库上下文实例</param>
        public DetailsModel(COMP3920_G3_Project10.Models.Project10Context context)
        {
            _context = context;  // 将传入的上下文赋值给私有字段
        }

        /// <summary>
        /// 课程属性，用于存储当前显示的课程信息
        /// </summary>
        public Course Course { get; set; } = default!;

        /// <summary>
        /// 处理GET请求的方法，用于获取课程详情
        /// </summary>
        /// <param name="id">课程ID</param>
        /// <returns>返回页面结果或404 Not Found</returns>
        public async Task<IActionResult> OnGetAsync(string? id)
        {
            // 检查课程ID是否为空
            if (id == null || _context.Courses == null)
            {
                return NotFound();  // 如果ID为空，返回404未找到
            }

            var course = await _context.Courses.Include(c => c.Instructor).FirstOrDefaultAsync(m => m.CourseId == id);

            // 检查课程是否存在
            if (course == null)
            {
                return NotFound();
            }
            else
            {
                // 课程存在，保留当前值
                Course = course;
            }
            // 返回页面
            return Page();
        }
    }
}