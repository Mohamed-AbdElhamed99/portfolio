using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>A service offering. Scalar sidebar fields live here; repeating
/// lists (features, process steps, gallery) are child tables.</summary>
[Table("Services")]
public class Service
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(160)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(60)]
    public string? Icon { get; set; }

    [Column(TypeName = "TEXT")]
    public string? ShortDesc { get; set; }

    [Column(TypeName = "TEXT")]
    public string? FullDesc { get; set; }

    [MaxLength(60)]
    public string? Badge { get; set; }

    // Sidebar meta
    [MaxLength(60)]
    public string? Duration { get; set; }

    [MaxLength(60)]
    public string? TeamSize { get; set; }

    [MaxLength(60)]
    public string? Delivery { get; set; }

    [MaxLength(60)]
    public string? Support { get; set; }

    public bool IsFeatured { get; set; }

    public int SortOrder { get; set; }

    // Navigation
    public ICollection<ServiceFeature> Features { get; set; } = new List<ServiceFeature>();
    public ICollection<ServiceProcess> ProcessSteps { get; set; } = new List<ServiceProcess>();
    public ICollection<ServiceImage> Images { get; set; } = new List<ServiceImage>();
}
