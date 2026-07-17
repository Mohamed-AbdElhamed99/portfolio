using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>Project-showcase gallery image on a service detail page.</summary>
[Table("ServiceImages")]
public class ServiceImage
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ServiceId { get; set; }

    [Required]
    [MaxLength(255)]
    public string ImageUrl { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    [ForeignKey(nameof(ServiceId))]
    public Service? Service { get; set; }
}
