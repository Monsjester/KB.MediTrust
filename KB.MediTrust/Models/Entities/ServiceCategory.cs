using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("ServiceCategories")]
    public class ServiceCategory
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public virtual ICollection<Service>? Services { get; set; } = new List<Service>();
    }
}
