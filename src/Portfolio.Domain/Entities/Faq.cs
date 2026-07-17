using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>Frequently asked question accordion item.</summary>
[Table("Faqs")]
public class Faq
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string Question { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "TEXT")]
    public string Answer { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
