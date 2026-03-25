using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("Doctors")]
    public class Doctor
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        [ValidateNever]
        public string? ImageUrl { get; set; }
        public string? FullName { get; set; }
        public string? Specialization { get; set; }
        public string? Description { get; set; }
        public byte? Experience { get; set; }
        public string? ButtonTitle { get; set; }
        public string? ButtonUrl { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? Email { get; set; }
    }
}
