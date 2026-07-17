using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>Image in a project's detail-page slider.</summary>
[Table("ProjectImages")]
public class ProjectImage
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ProjectId { get; set; }

    [Required]
    [MaxLength(255)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Caption { get; set; }

    public int SortOrder { get; set; }

    [ForeignKey(nameof(ProjectId))]
    public Project? Project { get; set; }
}
