using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Model.Master.Events
{
    [Table("PropertyEventMappings", Schema = "Events")]
    public class PropertyEventMapping
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long PropertyId { get; set; }

        [Required]
        public long EventZoneId { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal DistanceFromEvent { get; set; }

        [Required]
        [MaxLength(10)]
        public string DistanceUnit { get; set; } = "KM";

        [Required]
        [MaxLength(30)]
        public string EventApprovalStatus { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(EventZoneId))]
        public EventZone? EventZone { get; set; }
    }
}