using System; // 引入System命名空间，提供基础类和基类型
using System.Collections.Generic; // 引入泛型集合接口和类的命名空间
using System.Linq; // 引入包含LINQ相关功能的命名空间
using System.Threading.Tasks; // 引入提供异步编程模型的类型
using Microsoft.AspNetCore.Mvc; // 引入ASP.NET Core MVC的核心功能
using Microsoft.AspNetCore.Mvc.RazorPages; // 引入Razor Pages相关的功能
using Microsoft.AspNetCore.Mvc.Rendering; // 引入用于辅助呈现数据的类型
using COMP3920_G3_Project10.Models; // 引入项目中的数据模型
using Microsoft.EntityFrameworkCore; // 引入Entity Core Framework相关功能



namespace COMP3920_G3_Project10.Pages.Courses // 定义课程相关的Razor Pages命名空间
{

    public class CreateModel : PageModel // 定义创建课程的页面模型类，继承自PageModel
    {

        private readonly COMP3920_G3_Project10.Models.Project10Context _context; // 声明数据库上下文实例，用于与数据库交互


        // 构造函数，依赖注入数据库上下文
        public CreateModel(COMP3920_G3_Project10.Models.Project10Context context)
        {
            _context = context; // 将传入的上下文赋值给私有字段
        }

        public SelectList InstructorOptions { get; set; } = default!; // 定义一个下拉列表，用于选择教师


        // 使用模型绑定属性，自动绑定HTTP请求数据到Course属性
        [BindProperty]
        public Course Course { get; set; } = default!; // 定义课程属性，并设置默认值为空

        public async Task OnGetAsync()
        {
            var instructors = await _context.Instructors
                .Select(i => new { i.InstructorId,FullName =$"{i.FirstName} {i.LastName}" })
                .ToListAsync(); // 异步获取教师列表
            InstructorOptions = new SelectList(instructors, "InstructorId", "FullName"); // 创建下拉列表选项
        }

        // 处理POST请求的异步方法，用于提交新课程数据
        public async Task<IActionResult> OnPostAsync()
        {
            // 新增：打印模型验证状态
            Console.WriteLine("提交讲师id：" + Course.InstructorId);
            Console.WriteLine("模型验证状态：" + ModelState.IsValid);
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine("验证错误：" + error.ErrorMessage);
            }

            // 检查模型状态是否有效
            if (!ModelState.IsValid || _context.Courses == null || Course == null)
            {
                // 如果模型无效，返回当前页面
                return Page();
            }

            try
            {
                // 将新课程添加到数据库上下文中
                _context.Courses.Add(Course);
                // 异步保存更改到数据库
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("数据库保存失败：" + ex.Message);
                ModelState.AddModelError("", "提交失败，请检查数据");
                var instructors = await _context.Instructors.Select(i => new { i.InstructorId }).ToListAsync();
                InstructorOptions = new SelectList(instructors, "InstructorId");
                return Page();
            }


            // 重定向到课程列表页面
            return RedirectToPage("/Courses/Courses");
        }
    }
}
