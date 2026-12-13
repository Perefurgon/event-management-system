using EventManagement.Api.Data;
using EventManagement.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly InMemoryStore _store;

    public EventsController(InMemoryStore store) => _store = store;

    // GET: api/events
    [HttpGet]
    public ActionResult<IEnumerable<Event>> GetAll() => Ok(_store.Events);

    // GET: api/events/5
    [HttpGet("{id:int}")]
    public ActionResult<Event> GetById(int id)
    {
        var ev = _store.Events.FirstOrDefault(e => e.Id == id);
        return ev is null ? NotFound() : Ok(ev);
    }

    // POST: api/events
    [HttpPost]
    public ActionResult<Event> Create(Event input)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var created = _store.Add(input);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/events/5
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Event input)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return _store.Update(id, input) ? NoContent() : NotFound();
    }

    // DELETE: api/events/5
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) => _store.Delete(id) ? NoContent() : NotFound();
}
