using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("HomePages")]
    public class HomePage
    {
        [Key]
        public Guid Id { get; set; }

        #region Banner
        public string? BannerUpperTitle { get; set; }
        public string? BannerTitle { get; set; }
        public string? BannerDescription { get; set; }
        public string? BannerLeftButtonTitle { get; set; }
        public string? BannerLeftButtonUrl { get; set; }
        public string? BannerRightButtonTitle { get; set; }
        public string? BannerRightButtonUrl { get; set; }

        public string? BannerEmergencyLineTitle { get; set; }
        public string? BannerEmergencyLinePhone { get; set; }
        public string? BannerEmergencyLineIconClass { get; set; }

        public string? BannerWorkingHoursTitle { get; set; }
        public string? BannerWorkingHoursDescription { get; set; }
        public string? BannerWorkingHoursIconClass { get; set; }

        public string? BannerFeature1IconClass { get; set; }
        public string? BannerFeature1Title { get; set; }
        public string? BannerFeature1Description { get; set; }

        public string? BannerFeature2IconClass { get; set; }
        public string? BannerFeature2Title { get; set; }
        public string? BannerFeature2Description { get; set; }

        public string? BannerFeature3IconClass { get; set; }
        public string? BannerFeature3Title { get; set; }
        public string? BannerFeature3Description { get; set; }

        [ValidateNever]
        public string? BannerImageUrl { get; set; }
        #endregion

        #region About
        public string? AboutTitle { get; set; }
        public string? AboutDescription { get; set; }
        [ValidateNever]
        public string? AboutImageUrl { get; set; }

        public string? AboutLeftCardTitle { get; set; }
        public string? AboutLeftCardDescription { get; set; }
        public string? AboutLeftCardIconClass { get; set; }

        public string? AboutRightCardTitle { get; set; }
        public string? AboutRightCardDescription { get; set; }
        public string? AboutRightCardIconClass { get; set; }

        public string? AboutLeftButtonTitle { get; set; }
        public string? AboutLeftButtonUrl { get; set; }
        public string? AboutRightButtonTitle { get; set; }
        public string? AboutRightButtonUrl { get; set; }

        public string? AboutExperienceTitle { get; set; }
        public byte? AboutExperienceYear { get; set; }
        #endregion

        //Accredition
        public string? AccreditionTitle { get; set; }

        //Departments
        public string? DepartmentsTitle { get; set; }
        public string? DepartmentsDescription { get; set; }

        //Services
        public string? ServicesTitle { get; set; }
        public string? ServicesDescription { get; set; }

        //Doctors
        public string? DoctorsTitle { get; set; }
        public string? DoctorsDescription { get; set; }

        #region Call To Action
        //Call to Action (CA)
        public string? CATitle { get; set; }
        public string? CADescription { get; set; }
        public string? CALeftButtonTitle { get; set; }
        public string? CALeftButtonUrl { get; set; }
        public string? CARightButtonTitle { get; set; }
        public string? CARightButtonUrl { get; set; }
        public virtual ICollection<CAItem>? CAItems { get; set; } = new List<CAItem>();
        #endregion

        #region Emergency Line
        //Emergency Line (EL)
        public string? ELTitle { get; set; }
        public string? ELDescription { get; set; }
        public string? ELIconClass { get; set; }
        public string? ELButtonTitle { get; set; }
        public string? ELButtonUrl { get; set; }
        #endregion

        #region Emergency
        public string? EmergencyTitle { get; set; }
        public string? EmergencyDescription { get; set; }

        public string? EmergencyAlertTitle { get; set; }
        public string? EmergencyAlertDescription { get; set; }
        public string? EmergencyAlertIconClass { get; set; }
        public string? EmergencyAlertButtonTitle { get; set; }
        public string? EmergencyAlertButtonUrl { get; set; }

        public virtual ICollection<EmergencyItem>? EmergencyItems { get; set; } = new List<EmergencyItem>();

        public string? EmergencyQuickActionsTitle { get; set; }
        public virtual ICollection<EmergencyQAItem>? EmergencyQAItems { get; set; } = new List<EmergencyQAItem>();

        public string? EmergencyTipsTitle { get; set; }
        public string? EmergencyTips { get; set; }
        #endregion
    }
}
