using Microsoft.AspNetCore.Mvc;

namespace Anvidha_Ecom.API.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
