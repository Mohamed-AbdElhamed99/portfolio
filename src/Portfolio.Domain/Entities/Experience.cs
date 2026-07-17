using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>Work experience card in the resume section.</summary>
[Table("Experiences")]
public class Experience
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Role { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Company { get; set; } = string.Empty;

    [MaxLength(60)]
    public string? Duration { get; set; }

    [Column(TypeName = "TEXT")]
    public string? Description { get; set; }

    /// <summary>One achievement per line (or store JSON). Rendered as a bullet list.</summary>
    [Column(TypeName = "TEXT")]
    public string? Achievements { get; set; }

    public int SortOrder { get; set; }
}
