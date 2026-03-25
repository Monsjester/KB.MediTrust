using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace KB.MediTrust.Areas.ManagementArea.Models
{
    public class DepartmentDto
    {
        [ValidateNever]
        public Guid? Id { get; set; }

        //Department
        public string? Title { get; set; }
        public string? Subtitle { get; set; }
        public string? IconClass { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImageAlt { get; set; }
        public string? Description { get; set; }
        public string? ButtonTitle { get; set; }

        //Department Detail
        public string? DepartmentDetailService1Title { get; set; }
        public string? DepartmentDetailService1Description { get; set; }
        public string? DepartmentDetailService1IconClass { get; set; }
        public string? DepartmentDetailService2Title { get; set; }
        public string? DepartmentDetailService2Description { get; set; }
        public string? DepartmentDetailService2IconClass { get; set; }
        public string? DepartmentDetailService3Title { get; set; }
        public string? DepartmentDetailService3Description { get; set; }
        public string? DepartmentDetailService3IconClass { get; set; }
        public int DepartmentDetailPatientCount { get; set; }
        public string? DepartmentDetailPatientTitle { get; set; }
        public int DepartmentDetailDoctorCount { get; set; }
        public string? DepartmentDetailDoctorTitle { get; set; }
        public int DepartmentDetailSuccessRate { get; set; }
        public string? DepartmentDetailSuccessTitle { get; set; }
        public int DepartmentDetailServiceCount { get; set; }
        public string? DepartmentDetailServiceTitle { get; set; }
        public string? DepartmentDetailServicesTitle { get; set; }
        public string? DepartmentDetailServicesDescription { get; set; }
        public string? DepartmentDetailServices { get; set; }
        public string? DepartmentDetailAppointmentTitle { get; set; }
        public string? DepartmentDetailAppointmentDescription { get; set; }
        public string? DepartmentDetailAppointmentButtonTitle { get; set; }
        public string? DepartmentDetailAppointmentImageUrl { get; set; }
        public string? DepartmentDetailAppointmentImageAlt { get; set; }
        public string? DepartmentDetailRightButtonTitle { get; set; }
        public string? DepartmentDetailRightButtonUrl { get; set; }
    }
}
