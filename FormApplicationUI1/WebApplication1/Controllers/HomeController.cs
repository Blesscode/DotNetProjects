using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [RoutePrefix("User")]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
       

        public ActionResult Contact()
        {
            // read the message passed from Registration
            ViewBag.Message = TempData["Message"];

            return View();
        }
    }
}