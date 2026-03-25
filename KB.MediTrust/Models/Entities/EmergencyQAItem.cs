using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("EmergencyQAItems")]
    public class EmergencyQAItem
    {
        [Key]
        public Guid Id { get; set; }

        public string? IconClass { get; set; }
        public string? Title { get; set; }
        public string? LinkUrl { get; set; }

        public Guid PageId { get; set; }
        [ForeignKey(nameof(PageId))]
        public virtual HomePage? HomePage { get; set; }
    }
}
