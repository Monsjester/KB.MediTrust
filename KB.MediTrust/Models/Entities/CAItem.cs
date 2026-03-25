using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KB.MediTrust.Models.Entities
{
    [Table("CAItems")]
    public class CAItem
    {
        [Key]
        public Guid Id { get; set; }

        public string? IconClass { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? ButtonTitle { get; set; }
        public string? ButtonUrl { get; set; }
        public Guid PageId { get; set; }
        [ForeignKey(nameof(PageId))]
        public virtual HomePage? Page { get; set; }
    }
}
