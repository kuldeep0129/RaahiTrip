using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Model.Master.Events
{
    [Table("EventDateRules", Schema = "Events")]
    public class EventDateRule
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long EventId { get; set; }

        [ForeignKey(nameof(EventId))]
        public Event? Event { get; set; }

        [Required]
        [MaxLength(150)]
        public string RuleName { get; set; } = string.Empty;

        [Column(TypeName = "date")]
        public DateTime StartDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime EndDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string RuleType { get; set; } = string.Empty;

        // JSON data will be stored as string
        [Required]
        public string RuleValue { get; set; } = "{}";

        public int Priority { get; set; }

        [Column(TypeName = "datetime2(3)")]
        public DateTime CreatedAt { get; set; }
    }
}