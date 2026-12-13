using System.ComponentModel.DataAnnotations;

namespace EventManagement.Shared.Models;

/// <summary>
/// Событие (мероприятие). Базовая сущность системы управления событиями.
/// </summary>
public class Event
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название события обязательно")]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required]
    public DateTime StartsAt { get; set; }

    [StringLength(200)]
    public string? Location { get; set; }

    [Range(1, 100000, ErrorMessage = "Вместимость должна быть положительной")]
    public int Capacity { get; set; }

    public List<Registration> Registrations { get; set; } = new();
}
