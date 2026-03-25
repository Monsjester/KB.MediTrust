using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("Testimonials")]
    public class Testimonial
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Author { get; set; }
        public string? AuthorJob { get; set; }
        [ValidateNever]
        public string? AuthorImageUrl { get; set; }
    }
}
