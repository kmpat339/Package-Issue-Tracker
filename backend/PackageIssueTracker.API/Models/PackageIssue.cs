using System.ComponentModel.DataAnnotations;

namespace PackageIssueTracker.API.Models
{
    public class PackageIssue
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string TrackingId { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Open";
        
        public string? AiSuggestion { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
