using Form2.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.Mvc;

namespace Form2.Controllers
{
    public class UsersController : Controller
    {
        private ApplicationContext db = new ApplicationContext();

        public ActionResult Registration()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Registration(User userOne)
        {
            if (ModelState.IsValid) {
                //db save
                db.Users.Add(userOne);
                db.SaveChanges();
                TempData["message"] = $"registration successfull for user{userOne.Name}";
                return View();
               
            }
            return View(userOne);
        }

        public ActionResult Login() { 
         return View();
        }

        [HttpPost]
        public ActionResult Login(String Email,String Password) {


            var user = db.Users.FirstOrDefault(u => u.Email == Email && u.Password == Password);

            if (user!=null) {
                //check if email is present or not
                Console.WriteLine("Login successful!");
                return View();
            }
            return View();
        }
        
    }
}
