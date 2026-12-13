using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Web.Controllers;

public class HomeController : Controller
{
    // Стартовая страница перенаправляет на список событий.
    public IActionResult Index() => RedirectToAction("Index", "Events");

    public IActionResult Error() => View();
}
