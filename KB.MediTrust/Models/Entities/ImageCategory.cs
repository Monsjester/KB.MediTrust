using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("ImageCategories")]
    public class ImageCategory
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public virtual ICollection<GalleryImage>? GalleryImages { get; set; } = new List<GalleryImage>();
    }
}
