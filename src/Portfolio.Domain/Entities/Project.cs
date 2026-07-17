using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>A portfolio project. Scalar detail fields live here; the image
/// slider and key-features list are child tables.</summary>
[Table("Projects")]
public class Project
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int CategoryId { get; set; }

    [Required]
    [MaxLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(180)]
    public string Slug { get; set; } = string.Empty;

    [Column(TypeName = "TEXT")]
    public string? ShortDesc { get; set; }

    [Column(TypeName = "TEXT")]
    public string? Overview { get; set; }

    [Column(TypeName = "TEXT")]
    public string? Challenge { get; set; }

    [Column(TypeName = "TEXT")]
    public string? Solution { get; set; }

    [MaxLength(150)]
    public string? Client { get; set; }

    [MaxLength(60)]
    public string? ProjectDate { get; set; }

    [Url]
    [MaxLength(255)]
    public string? ProjectUrl { get; set; }

    [MaxLength(255)]
    public string? CoverImage { get; set; }

    public bool IsPublished { get; set; } = true;

    public int SortOrder { get; set; }

    // Navigation
    [ForeignKey(nameof(CategoryId))]
    public PortfolioCategory? Category { get; set; }

    public ICollection<ProjectImage> Images { get; set; } = new List<ProjectImage>();
    public ICollection<ProjectFeature> Features { get; set; } = new List<ProjectFeature>();
}
