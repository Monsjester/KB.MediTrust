using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("Faqs")]
    public class Faq
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        public string? Question { get; set; }
        public string? Answer { get; set; }

        [Required]
        public Guid PageId { get; set; }
        [ForeignKey(nameof(PageId))]
        public virtual FaqPage? Page { get; set; }
    }
}
