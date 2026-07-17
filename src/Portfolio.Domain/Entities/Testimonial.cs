using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>A testimonial or critic review. Type distinguishes the two
/// display styles in the template ("slider" vs "critic").</summary>
[Table("Testimonials")]
public class Testimonial
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(120)]
    public string? Role { get; set; }

    [Required]
    [Column(TypeName = "TEXT")]
    public string Quote { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    /// <summary>"slider" or "critic".</summary>
    [MaxLength(20)]
    public string Type { get; set; } = "slider";

    public int SortOrder { get; set; }
}
