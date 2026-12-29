
using Domain.Entity.Common;
using Domain.Entity.Model.Master.Geography;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Model.Master.Events
{
    public class Event : BaseDbModel
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string EventName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string EventCode { get; set; } = string.Empty;

        public int DestinationId { get; set; }

        [ForeignKey(nameof(DestinationId))]
        public Destinations? Destination { get; set; }

        [Column(TypeName = "date")]
        public DateTime StartDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime EndDate { get; set; }

        public string? Description { get; set; }

        [MaxLength(30)]
        public string EventStatus { get; set; } = "Upcoming";
    }
}
