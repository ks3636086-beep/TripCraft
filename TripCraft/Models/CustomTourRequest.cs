using System;
using System.ComponentModel.DataAnnotations;

namespace TripCraft.Models
{
    public class CustomTourRequest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Destination is required")]
        [StringLength(100)]
        public string Destination { get; set; } = string.Empty;

        [Required(ErrorMessage = "Travel date is required")]
        [DataType(DataType.Date)]
        public DateTime TravelDate { get; set; }

        [Range(1, 30, ErrorMessage = "Days must be between 1 and 30")]
        public int Days { get; set; } = 3;

        [Range(1, 50, ErrorMessage = "Travelers must be at least 1")]
        public int Travelers { get; set; } = 2;

        [Required]
        public string BudgetRange { get; set; } = "₹25,000 - ₹50,000";

        [Required]
        public string HotelType { get; set; } = "3-Star";

        public string? Notes { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}