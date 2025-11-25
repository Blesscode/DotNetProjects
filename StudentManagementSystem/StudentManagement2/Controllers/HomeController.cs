using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentManagement2.Models.ViewModels;
using StudentManagement2.Data;
using StudentManagement2.Models.Entity;
using Microsoft.EntityFrameworkCore;


namespace StudentManagement2.Controllers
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
        [HttpPost]
        public async Task<IActionResult> Register(StudentRegisterViewModel regmodel)
        {
            if (ModelState.IsValid) {
                // 1 Convert ViewModel → Entity Manually
                var student = new StudentEntity
                {
                    SName = regmodel.StudentName,
                    SEmail = regmodel.StudentEmail,
                    SPhone = regmodel.StudentPhone,
                    SPwd = regmodel.SPwd,

                };
                var selectedSubjects = await _context.Subjecttbl
      .Where(s => regmodel.SubjectIds.Contains(s.SubjectId))
      .ToListAsync();

                // Attach to navigation property
                student.SSubjects = selectedSubjects;
                // 2 add view model data to entity model
                await _context.Studenttbl.AddAsync(student);
                // 3 save to db
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }
            // Re-fill dropdown when validation fails
            regmodel.Subjects = new SelectList(_context.Subjecttbl, "Id", "SubjectName");

            return View(regmodel);
        }
        public IActionResult Login()
        {
            return View();
        }
    }
}
