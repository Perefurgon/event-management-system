using System.ComponentModel.DataAnnotations;

namespace EventManagement.Shared.Models;

/// <summary>
/// Регистрация участника на событие.
/// </summary>
public class Registration
{
    public int Id { get; set; }

    public int EventId { get; set; }

    [Required(ErrorMessage = "Имя участника обязательно")]
    [StringLength(150, MinimumLength = 2)]
    public string ParticipantName { get; set; } = string.Empty;

    [Required]
    [EmailAddress(ErrorMessage = "Некорректный email")]
    public string Email { get; set; } = string.Empty;

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}
