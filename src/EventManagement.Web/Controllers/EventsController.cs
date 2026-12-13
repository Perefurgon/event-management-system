using EventManagement.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Web.Controllers;

/// <summary>
/// Фронтенд-контроллер. В полной версии данные берутся из Web API по HttpClient;
/// в каркасе используется статический список (заглушка).
/// </summary>
public class EventsController : Controller
{
    private static readonly List<Event> _events = new()
    {
        new Event { Id = 1, Title = "Демо-конференция", StartsAt = DateTime.Now.AddDays(7), Location = "Минск", Capacity = 100 }
    };

    // GET: /Events
    public IActionResult Index() => View(_events);

    // GET: /Events/Create
    public IActionResult Create() => View(new Event { StartsAt = DateTime.Now.AddDays(1) });

    // POST: /Events/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Event model)
    {
        if (!ModelState.IsValid) return View(model);
        model.Id = _events.Count == 0 ? 1 : _events.Max(e => e.Id) + 1;
        _events.Add(model);
        return RedirectToAction(nameof(Index));
    }
}
