using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("Services")]
    public class Service
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public virtual ServiceCategory? Category { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? IconClass { get; set; }
        public string? Benefits { get; set; }
        public virtual ServiceDetail? ServiceDetail { get; set; } = new ServiceDetail();
        public virtual ICollection<ServiceCard> Cards { get; set; } = new List<ServiceCard>();
    }
}
