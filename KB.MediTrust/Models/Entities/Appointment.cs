using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("Appointments")]
    public class Appointment
    {
        [Key]
        public Guid Id { get; set; }

        public string? Title { get; set; }
        public string? Description { get; set; }

        public string? Info1IconClass { get; set; }
        public string? Info1Title { get; set; }
        public string? Info1Description { get; set; }

        public string? Info2IconClass { get; set; }
        public string? Info2Title { get; set; }
        public string? Info2Description { get; set; }

        public string? Info3IconClass { get; set; }
        public string? Info3Title { get; set; }
        public string? Info3Description { get; set; }

        public string? HotlineTitle { get; set; }
        public string? HotlineDescription { get; set; }

        public string? FormButtonTitle { get; set; }

        public virtual ICollection<AppointmentProcessItem>? ProcessItems { get; set; } = new List<AppointmentProcessItem>();
    }
}
