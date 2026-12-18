using Domain.Entity.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Model.Master.Geography
{
    public class Destinations : BaseDbModel
    {
        [Key]
        public int Id { get; set; }
        public int? CityId { get; set; }
        [ForeignKey(nameof(CityId))]
        public Citys City { get; set; }
        public int? ParentDestinationId { get; set; }
        [ForeignKey(nameof(ParentDestinationId))]
        public Destinations? Destination { get; set; }
        public string? DestinationName { get; set; }
    }
}
