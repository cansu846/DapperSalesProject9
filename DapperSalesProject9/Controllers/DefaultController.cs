using Microsoft.AspNetCore.Mvc;

namespace DapperSalesProject9.Controllers
{
    public class DefaultController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
