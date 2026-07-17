using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>Rotating job titles for the hero typed-text effect (Designer, Developer, ...).</summary>
[Table("HeroRoles")]
public class HeroRole
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(80)]
    public string Title { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
