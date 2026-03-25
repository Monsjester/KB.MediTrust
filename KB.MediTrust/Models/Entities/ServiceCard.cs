using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("ServiceCards")]
    public class ServiceCard
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        public Guid ServiceId { get; set; }
        [ForeignKey(nameof(ServiceId))]
        public virtual Service? Service { get; set; }
        public string? IconClass { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? ButtonTitle { get; set; }
        public string? ButtonUrl { get; set; }
    }
}
