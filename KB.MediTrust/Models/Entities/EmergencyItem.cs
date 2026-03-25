using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("EmergencyItems")]
    public class EmergencyItem
    {
        [Key]
        public Guid Id { get; set; }
        public string? IconClass { get; set; }
        public string? Title { get; set; }

        public string? Phone { get; set; }

        public string? Line2Icon { get; set; }
        public string? Line2Content { get; set; }
        public bool ShowLine2Icon { get; set; }

        public string? Line3Content { get; set; }

        public string? ButtonTitle { get; set; }
        public string? ButtonUrl { get; set; }

        public Guid PageId { get; set; }
        [ForeignKey(nameof(PageId))]
        public virtual HomePage? HomePage { get; set; }
    }
}
