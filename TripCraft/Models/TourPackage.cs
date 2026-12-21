using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TripCraft.Models
{
    public class TourPackage
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string Destination { get; set; } = string.Empty;
        public string TripType { get; set; } = string.Empty;

        public int Days { get; set; }
        public int Nights { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [StringLength(300)]
        public string? Image { get; set; }

        public string? Description { get; set; }
        public string? Includes { get; set; }
        public string? Excludes { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}