using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("Departments")]
    public class Department
    {
        [Key]
        public Guid Id { get; set; }

        public string? Title { get; set; }
        public string? Subtitle { get; set; }
        public string? IconClass { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImageAlt { get; set; }
        public string? Description { get; set; }
        public string? ButtonTitle { get; set; }

        public virtual DepartmentDetail? DepartmentDetail { get; set; }
    }
}
