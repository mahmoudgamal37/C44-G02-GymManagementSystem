using System.Diagnostics;
using GymManagementBLL.Services.Interfaces;
using GymManagementDAL.Entities;
using GymManagementPL.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAnalyticsService _analyticsService;

        public HomeController(IAnalyticsService analyticsService)
        {
            this._analyticsService = analyticsService;
        }
        public IActionResult Index()
        {
            var ViewData = _analyticsService.GetAnalyticsData();
            return View(ViewData);
        }

        public JsonResult Trainers() {
            var Trainers = new List<Trainer>() {
            new Trainer() { Name = "Ahmed" , Phone ="123456789"},
            new Trainer() { Name = "Amr" , Phone ="123987654"}
        };
            return Json(Trainers);
        }

        public RedirectResult Redirect() {
            return Redirect("https://www.notion.so/Session-04-28de70950080800794e8d598d383376e");

        }

        public ContentResult Content()
        {
            return Content("<h1> Hello From Gym Management System</h1>", "text/html");

        }

        //public FileResult DownlodeFile() {
        //    var FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "css", "style.css");
        //    var FileBytes = System.IO.File.ReadAllBytes(FilePath);
        //    return File(FileBytes,"text/css","DownloadableSite.css");
        
        //}
    }

}
