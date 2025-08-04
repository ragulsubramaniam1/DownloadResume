using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DownloadResumeCV.Controllers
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
        public ActionResult DownloadResume()
        {
            string filePath = Server.MapPath("~/Content/RagulCV.pdf");
            string fileName = "RagulCV.pdf";
            return File(filePath, "application/pdf", fileName);
        }
    }
}