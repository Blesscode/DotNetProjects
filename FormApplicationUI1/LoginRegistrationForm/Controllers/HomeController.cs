using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LoginRegistrationForm.Models;

namespace LoginRegistrationForm.Controllers
{
    public class HomeController : Controller
    {
        private ApplicationContext _context=new ApplicationContext();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Register()
        {
           

            return View();
        }
        [HttpPost]
        public ActionResult Register(User user)
        {
            Console.WriteLine(user);
            if (ModelState.IsValid) { 
                _context._Users.Add(user);
                _context.SaveChanges();
               return RedirectToAction("Login");
            }

            return View(user);
        }
        public ActionResult Login()
        {
           

            return View();
        }
        [HttpPost]
        public ActionResult Login(String Email,String Password)
        {
            if (User != null)
            {
                var user =_context._Users.FirstOrDefault(u=>u.Email == Email && u.Password==Password );
                //take to user page
                Console.WriteLine(user);
               return RedirectToAction("Index");
            }

            return View();
        }
    }
}