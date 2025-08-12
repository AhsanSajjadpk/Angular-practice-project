using Microsoft.AspNetCore.Mvc;

namespace CoreAngular.Server.Controllers.Inventory
{
    public class InventoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
