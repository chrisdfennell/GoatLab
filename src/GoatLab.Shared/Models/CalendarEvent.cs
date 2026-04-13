using System.ComponentModel.DataAnnotations;

namespace GoatLab.Shared.Models;

public class CalendarEvent
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public DateTime Start { get; set; }
    public DateTime? End { get; set; }

    public bool AllDay { get; set; }

    [MaxLength(20)]
    public string? Color { get; set; }

    /// <summary>Optional link to a goat this event relates to</summary>
    public int? GoatId { get; set; }
    public Goat? Goat { get; set; }

    public RecurrenceInterval Recurrence { get; set; } = RecurrenceInterval.None;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
