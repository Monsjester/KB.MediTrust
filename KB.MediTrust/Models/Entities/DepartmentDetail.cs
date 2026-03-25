using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("DepartmentDetails")]
    public class DepartmentDetail
    {
        [Key]
        [ForeignKey(nameof(Department))]
        public Guid Id { get; set; }

        public string? Service1Title { get; set; }
        public string? Service1Description { get; set; }
        public string? Service1IconClass { get; set; }

        public string? Service2Title { get; set; }
        public string? Service2Description { get; set; }
        public string? Service2IconClass { get; set; }

        public string? Service3Title { get; set; }
        public string? Service3Description { get; set; }
        public string? Service3IconClass { get; set; }

        public int PatientCount { get; set; }
        public string? PatientTitle { get; set; }
        public int DoctorCount { get; set; }
        public string? DoctorTitle { get; set; }
        public int SuccessRate { get; set; }
        public string? SuccessTitle { get; set; }
        public int ServiceCount { get; set; }
        public string? ServiceTitle { get; set; }

        public string? ServicesTitle { get; set; }
        public string? ServicesDescription { get; set; }
        public string? Services { get; set; }

        public string? AppointmentTitle { get; set; }
        public string? AppointmentDescription { get; set; }
        public string? AppointmentButtonTitle { get; set; }
        public string? AppointmentImageUrl { get; set; }
        public string? AppointmentImageAlt { get; set; }
        public string? RightButtonTitle { get; set; }
        public string? RightButtonUrl { get; set; }

        public virtual Department? Department { get; set; } = new Department();
    }
}
