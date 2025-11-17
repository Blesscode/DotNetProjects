using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentManagement.Data;
using StudentManagement.Models.ViewModels;


namespace StudentManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationContext _context;
        public HomeController(ApplicationContext context) {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Register()
        {
            var vm = new StudentRegisterViewModel();
            //get dropdown data
            vm.Subjects = _context.Subjecttbl.Select(s=>new SelectListItem {Value=s.SubjectId.ToString()
                ,Text=s.SubjectName}).ToList();

            return View(vm);
        }
    }
}
