using System.ComponentModel.DataAnnotations;

namespace TripCraft.Models
{
    public class Destination
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Destination ka naam zaroori hai")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location ya Country daalo")]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Description { get; set; }

        [Range(0, 1000000)]
        public decimal? StartingPrice { get; set; }

        // Database mein sirf image ka path store hoga (jaise: /images/destinations/goa.jpg)
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; } = 0;
    }
}
