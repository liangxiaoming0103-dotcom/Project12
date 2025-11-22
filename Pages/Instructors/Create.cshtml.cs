using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using COMP3920_G3_Project10.Models;
using Microsoft.EntityFrameworkCore;



namespace COMP3920_G3_Project10.Pages.Instructors
{
    /// <summary>
    /// 创建课程模型的页面模型类
    /// 继承自PageModel，用于处理课程创建的页面逻辑
    /// </summary>
    public class CreateModel : PageModel
    {
        /// <summary>
        /// 数据库上下文，用于与数据库交互
        /// </summary>
        private readonly COMP3920_G3_Project10.Models.Project10Context _context;

        /// <summary>
        /// 构造函数，通过依赖注入获取数据库上下文实例
        /// </summary>
        /// <param name="context">数据库上下文对象</param>
        public CreateModel(COMP3920_G3_Project10.Models.Project10Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        /// <summary>
        /// 通过模型绑定获取的课程数据
        /// 使用required属性标记为必需字段
        /// </summary>
        [BindProperty]
        public Instructor Instructor { get; set; } = default!;

        /// <summary>
        /// 处理POST请求，用于提交新课程数据
        /// </summary>
        /// <returns>返回页面结果或重定向到课程列表页面</returns>
        public async Task<IActionResult> OnPostAsync()
        {
            // 检查模型状态是否有效
            if (!ModelState.IsValid)
            {
                // 如果模型无效，返回当前页面
                return Page();
            }

            _context.Instructors.Add(Instructor);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Instructors/Instructors");
        }
    }
}
