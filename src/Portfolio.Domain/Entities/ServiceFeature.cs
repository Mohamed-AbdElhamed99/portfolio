using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>"What You'll Get" item on a service detail page.</summary>
[Table("ServiceFeatures")]
public class ServiceFeature
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ServiceId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Column(TypeName = "TEXT")]
    public string? Description { get; set; }

    [MaxLength(60)]
    public string? Icon { get; set; }

    [ForeignKey(nameof(ServiceId))]
    public Service? Service { get; set; }
}
