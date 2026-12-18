using System.ComponentModel.DataAnnotations;

namespace TripCraft.Models;

public class TripInquiry
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required")]
    [Phone]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(120)]
    public string? Email { get; set; }

    [Range(1, 100)]
    public int TravelersCount { get; set; } = 2;

    public DateTime? TravelDate { get; set; }

    [StringLength(500)]
    public string? Message { get; set; }

    [StringLength(30)]
    public string Status { get; set; } = "New";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? TourPackageId { get; set; }
    public TourPackage? TourPackage { get; set; }
}