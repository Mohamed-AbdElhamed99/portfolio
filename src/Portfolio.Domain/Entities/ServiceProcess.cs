using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>Numbered "Our Process" step (01, 02, ...) on a service detail page.</summary>
[Table("ServiceProcess")]
public class ServiceProcess
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ServiceId { get; set; }

    [MaxLength(10)]
    public string? StepNo { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Column(TypeName = "TEXT")]
    public string? Description { get; set; }

    [ForeignKey(nameof(ServiceId))]
    public Service? Service { get; set; }
}
