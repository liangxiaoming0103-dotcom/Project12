using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace COMP3920_G3_Project10.Pages
{
    public class About_Us : PageModel
    {
        private readonly ILogger<About_Us> _logger;

        public About_Us(ILogger<About_Us> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            
        }
    }
}