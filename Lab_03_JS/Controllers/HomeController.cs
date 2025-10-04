using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lab_03_JS.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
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
        public ActionResult Lab_03()
        {
            ViewBag.Message = "Lab 03 page.";
            return View();
        }
        public ActionResult Lab_03_bt3()
        {
            ViewBag.Message = "Lab 03 JS page.";
            return View();
        }
    }
}