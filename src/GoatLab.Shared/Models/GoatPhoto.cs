using System.ComponentModel.DataAnnotations;

namespace GoatLab.Shared.Models;

public class GoatPhoto
{
    public int Id { get; set; }

    public int GoatId { get; set; }
    public Goat Goat { get; set; } = null!;

    [Required, MaxLength(500)]
    public string FilePath { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Caption { get; set; }

    public bool IsPrimary { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
