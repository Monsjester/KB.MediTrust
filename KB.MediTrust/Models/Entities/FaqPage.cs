using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("FaqPages")]
    public class FaqPage
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        public string? IconClass { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Email { get; set; }
        public string? EmailTitle { get; set; }
        public string? Phone { get; set; }
        public string? PhoneTitle { get; set; }
        public virtual ICollection<Faq>? Faqs { get; set; } = new List<Faq>();
    }
}
