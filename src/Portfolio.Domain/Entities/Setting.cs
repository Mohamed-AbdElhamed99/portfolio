using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>
/// Single-row table holding global site information shown across the portfolio
/// (hero, about, contact info, and the animated counters).
/// Seed exactly one row (Id = 1).
/// </summary>
[Table("Settings")]
public class Setting
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string SiteName { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Tagline { get; set; }

    [MaxLength(255)]
    public string? ProfileImage { get; set; }

    [MaxLength(255)]
    public string? SignatureImage { get; set; }

    [Column(TypeName = "TEXT")]
    public string? Bio { get; set; }

    [Column(TypeName = "TEXT")]
    public string? Quote { get; set; }

    [MaxLength(150)]
    public string? Location { get; set; }

    [EmailAddress]
    [MaxLength(150)]
    public string? Email { get; set; }

    [Phone]
    [MaxLength(40)]
    public string? Phone { get; set; }

    [Range(0, 100)]
    public int YearsExperience { get; set; }

    [Range(0, 100000)]
    public int ProjectsCompleted { get; set; }

    [Range(0, 100000)]
    public int HappyClients { get; set; }

    [MaxLength(255)]
    public string? ResumeUrl { get; set; }
}
