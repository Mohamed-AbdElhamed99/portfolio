using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>Badge shown in the skills summary (AWS Certified, Laravel Expert, ...).</summary>
[Table("Certifications")]
public class Certification
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
