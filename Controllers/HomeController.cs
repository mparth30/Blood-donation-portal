using Microsoft.AspNetCore.Mvc;

namespace BloodDonationPortal.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
