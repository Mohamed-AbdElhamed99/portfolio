using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>Key-feature bullet on a project's detail page.</summary>
[Table("ProjectFeatures")]
public class ProjectFeature
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ProjectId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Feature { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    [ForeignKey(nameof(ProjectId))]
    public Project? Project { get; set; }
}
