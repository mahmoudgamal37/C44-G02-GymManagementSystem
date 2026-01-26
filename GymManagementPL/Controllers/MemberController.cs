using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    public class MemberController : Controller
    {
        public IActionResult Index(int id)
        {
            return RedirectToRoute("Trainers", new {action = "GetTrainers"});
        }

        public IActionResult GetMembers(string name) {
            return View();
        
        }
        public IActionResult CreateMember() {
            return View();
        }

    }
}
