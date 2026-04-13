using System.ComponentModel.DataAnnotations;

namespace GoatLab.Shared.Models;

public class Barn
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>Optional map position — null if not placed yet.</summary>
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public ICollection<Pen> Pens { get; set; } = new List<Pen>();
}
