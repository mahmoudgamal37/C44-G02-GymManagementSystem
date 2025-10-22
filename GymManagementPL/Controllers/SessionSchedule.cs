using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    public class SessionSchedule : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
