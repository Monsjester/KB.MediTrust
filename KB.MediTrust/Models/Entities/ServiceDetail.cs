using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("ServiceDetails")]
    public class ServiceDetail
    {
        [Key]
        [ForeignKey(nameof(Service))]
        public Guid Id { get; set; }
        public virtual Service? Service { get; set; }
        [ValidateNever]
        public string? ImageUrl { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? IncludesTitle { get; set; }
        public string? Includes { get; set; }
        public string? IncludesLeftButtonTitle { get; set; }
        public string? IncludesLeftButtonUrl { get; set; }
        public string? IncludesRightButtonTitle { get; set; }
        public string? IncludesRightButtonUrl { get; set; }
        public string? AppointmentTitle { get; set; }
        public string? AppointmentDescription { get; set; }
        public string? AppointmentHours { get; set; }
        public string? AppointmentPhone { get; set; }
        public string? AppointmentLocation { get; set; }
        public string? BookingTitle { get; set; }
        public string? BookingDescription { get; set; }
        public string? BookingButtonTitle { get; set; }
        public string? BookingButtonUrl { get; set; }
        public string? BookingContactTitle { get; set; }
        public string? BookingContactPhone { get; set; }
    }
}
