using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("Certifications")]
    public class Certification
    {
        [Key]
        public Guid Id { get; set; }

        [ValidateNever]
        public string? ImageUrl { get; set; }
        public string? ImageAlt { get; set; }
    }
}
