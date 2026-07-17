using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>An individual skill bar with a percentage, belonging to a category.</summary>
[Table("Skills")]
public class Skill
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int CategoryId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 100)]
    public int Percentage { get; set; }

    public int SortOrder { get; set; }

    // Navigation
    [ForeignKey(nameof(CategoryId))]
    public SkillCategory? Category { get; set; }
}
