using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using COMP3920_G3_Project10.Models;
using Microsoft.EntityFrameworkCore;

namespace COMP3920_G3_Project10.Pages.Students
{
    /// <summary>
    /// 删除课程的页面模型类
    /// 继承自PageModel，用于处理课程删除相关的页面逻辑
    /// </summary>
    public class DeleteModel : PageModel
    {
        // 数据库上下文实例，用于与数据库交互
        private readonly COMP3920_G3_Project10.Models.Project10Context _context;

        /// <summary>
        /// 构造函数，通过依赖注入获取数据库上下文
        /// </summary>
        /// <param name="context">数据库上下文实例</param>
        public DeleteModel(COMP3920_G3_Project10.Models.Project10Context context)
        {
            _context = context;
        }

        /// <summary>
        /// 绑定属性，用于获取和设置课程信息
        /// 使用[BindProperty]特性进行模型绑定
        /// </summary>
        [BindProperty]
        public Student Student { get; set; } = default!;

        /// <summary>
        /// 处理GET请求，用于显示删除确认页面
        /// </summary>
        /// <param name="id">要删除的课程ID</param>
        /// <returns>页面结果或NotFound结果</returns>
        public async Task<IActionResult> OnGetAsync(string? id)
        {
            // 检查课程ID是否为空
            if (id == null)
            {
                return NotFound();
            }

            // 从数据库中查找指定ID的课程
            var student = await _context.Students.FirstOrDefaultAsync(m => m.StudentId == id);

            // 如果课程不存在，返回404
            if (student == null)
            {
                return NotFound();
            }
            else
            {
                // 设置课程属性
                Student = student;
            }
            return Page();
        }

        /// <summary>
        /// 处理POST请求，用于执行实际的删除操作
        /// </summary>
        /// <param name="id">要删除的课程ID</param>
        /// <returns>重定向到课程列表页面</returns>
        public async Task<IActionResult> OnPostAsync(string? id)
        {
            // 检查课程ID是否为空
            if (id == null)
            {
                return NotFound();
            }

            // 从数据库中查找指定ID的课程
            var student = await _context.Students.FindAsync(id);

            // 如果课程存在，则删除
            if (student != null)
            {
                Student = student;
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }


            return RedirectToPage("/Students/Students");
        }
    }
}