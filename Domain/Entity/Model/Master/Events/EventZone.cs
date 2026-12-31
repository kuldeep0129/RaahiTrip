
using Domain.Entity.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Model.Master.Events
{
    [Table("EventZones", Schema = "Events")]
    public class EventZone : BaseDbModel
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long EventId { get; set; }

        [ForeignKey(nameof(EventId))]
        public Event? Event { get; set; }

        [Required]
        [MaxLength(150)]
        public string ZoneName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string ZoneCode { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(9,6)")]
        public decimal? Latitude { get; set; }

        [Column(TypeName = "decimal(9,6)")]
        public decimal? Longitude { get; set; }
    }
}
