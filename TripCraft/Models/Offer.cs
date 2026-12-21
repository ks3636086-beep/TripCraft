using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TripCraft.Models
{
    public class Offer
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string BadgeText { get; set; } = "";
        public string Category { get; set; } = "holidays";
        public string? Image { get; set; }
        public string? LinkUrl { get; set; }
 
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
