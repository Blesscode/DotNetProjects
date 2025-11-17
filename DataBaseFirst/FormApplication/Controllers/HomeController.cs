using FormApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FormApplication.Controllers
{
    public class HomeController : Controller
    {
        FORMAPPDFEntities1 _context = new FORMAPPDFEntities1();
        // GET: Home
        public ActionResult Index()
        {
           var data = _context.USERTBs.ToList();
            return View(data);
        }
    }
}