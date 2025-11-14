using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using WebApplication1.Models;   // Here you need to reference your model namespace

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        // Use the previously created DbContext
        private UniversityContext db = new UniversityContext();

        // Home page: Display the full view (all Campuses and all Students)
        public ActionResult Index()
        {
            var model = new HomeIndexViewModel
            {
                Campuses = db.UniversityCampuses.Include(c => c.Students).ToList(),
                Students = db.Students.Include(s => s.Campus).ToList()
            };

            return View(model);   // Pass the model to Views/Home/Index.cshtml
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
