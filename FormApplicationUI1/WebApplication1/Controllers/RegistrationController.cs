using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class RegistrationController : Controller
    {
        // GET: /Registration/
 
        // POST: /Registration/
        [HttpGet]
        [Route("Index")]
        public ActionResult Index()
        {
            ViewBag.Message = "Please fill in your details.";

            return View();
        }
        [HttpPost]
        [Route("Index")]
        public ActionResult Index(User user)
        {
            if (ModelState.IsValid)
            {
                Console.WriteLine(user);
                //when you use ViewBag.Message in the RegistrationController, it only lasts for the current request.If you redirect to another action(like Contact), it disappears.
                ViewBag.Message = $"Registration successful! Welcome, {user.Name}.";
                // store message temporarily for the next page
                TempData["Message"] = $"Registration successful! Welcome, {user.Name}.";
                return RedirectToAction("Contact", "Home"); //contact action in home controller
            }

            return View(user);
        }
    }
}