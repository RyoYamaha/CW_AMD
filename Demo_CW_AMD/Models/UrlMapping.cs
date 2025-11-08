using System.ComponentModel.DataAnnotations;

namespace Demo_CW_AMD.Models
{
    public class UrlMapping
    {
        [Key] 
        public int Id { get; set; }
        public String ShortCode { get; set; } = string.Empty;
        public String OriginalUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
