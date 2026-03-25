using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("ContactPages")]
    public class ContactPage
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? WorkingHours { get; set; }
        public string? MapEmbedUrl { get; set; }
        public string? FormTitle { get; set; }
        public string? FormDescription { get; set; }
        public string? FormButtonTitle { get; set; }
    }
}
