using EventManagement.Api.Data;
using EventManagement.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/events/{eventId:int}/[controller]")]
public class RegistrationsController : ControllerBase
{
    private readonly InMemoryStore _store;

    public RegistrationsController(InMemoryStore store) => _store = store;

    // POST: api/events/5/registrations
    [HttpPost]
    public ActionResult<Registration> Register(int eventId, Registration input)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var result = _store.Register(eventId, input);
        return result is null ? NotFound($"Событие {eventId} не найдено") : Ok(result);
    }
}
