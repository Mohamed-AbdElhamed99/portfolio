using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>Social profile links shown in the sidebar and hero.</summary>
[Table("SocialLinks")]
public class SocialLink
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Platform { get; set; } = string.Empty;

    [Required]
    [Url]
    [MaxLength(255)]
    public string Url { get; set; } = string.Empty;

    [MaxLength(60)]
    public string? Icon { get; set; }

    public int SortOrder { get; set; }
}
