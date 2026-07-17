using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>Group header for a set of skill bars (Frontend, Backend, ...).</summary>
[Table("SkillCategories")]
public class SkillCategory
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(60)]
    public string? Icon { get; set; }

    public int SortOrder { get; set; }

    // Navigation
    public ICollection<Skill> Skills { get; set; } = new List<Skill>();
}
