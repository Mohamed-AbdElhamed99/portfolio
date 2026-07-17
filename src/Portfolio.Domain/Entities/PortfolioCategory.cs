using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Domain.Entities;

/// <summary>Filter category for the portfolio grid (UI/UX, Development, ...).</summary>
[Table("PortfolioCategories")]
public class PortfolioCategory
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Used as the isotope filter class, e.g. "filter-ui".</summary>
    [Required]
    [MaxLength(100)]
    public string FilterSlug { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    // Navigation
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
