using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("AboutPages")]
    public class AboutPage
    {
        [Key]
        public Guid Id { get; set; }

        [DisplayName("Sayfa Başlığı")]
        public string? Title { get; set; }
        public string? Description { get; set; }

        public int ExperienceCount { get; set; }
        public string? ExperienceTitle { get; set; }

        public int PatientsCount { get; set; }
        public string? PatientsTitle { get; set; }

        public string? LeftButtonTitle { get; set; }
        public string? LeftButtonUrl { get; set; }

        public string? RightButtonTitle { get; set; }
        public string? RightButtonUrl { get; set; }

        [ValidateNever]
        public string MainImageUrl { get; set; }
        public string? MainImageAlt { get; set; }

        [ValidateNever]
        public string LeftImageUrl { get; set; }
        public string? LeftImageAlt { get; set; }

        [ValidateNever]
        public string RightImageUrl { get; set; }
        public string? RightImageAlt { get; set; }

        public string? CertificationTitle { get; set; }
        public string? CertificationDescription { get; set; }
    }
}
