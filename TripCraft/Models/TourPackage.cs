using System.ComponentModel.DataAnnotations;

namespace TripCraft.Models;

public class TourPackage
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Package title is required")]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Destination is required")]
    [StringLength(100)]
    public string Destination { get; set; } = string.Empty;

    [Range(1, 365)]
    public int Days { get; set; }

    [Range(1, 10000000)]
    public decimal Price { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}