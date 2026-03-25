using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("ServicePages")]
    public class ServicePage
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        public string? IconClass { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? LeftButtonTitle { get; set; }
        public string? LeftButtonUrl { get; set; }
        public string? RightButtonTitle { get; set; }
        public string? RightButtonUrl { get; set; }
    }
}
