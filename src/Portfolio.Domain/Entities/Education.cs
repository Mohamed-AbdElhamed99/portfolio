using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>Degree / certificate entry in the education timeline.</summary>
[Table("Education")]
public class Education
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Degree { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Institution { get; set; } = string.Empty;

    [MaxLength(60)]
    public string? Year { get; set; }

    [Column(TypeName = "TEXT")]
    public string? Description { get; set; }

    public int SortOrder { get; set; }
}
