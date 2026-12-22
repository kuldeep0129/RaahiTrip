using Domain.Entity.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Model.Master.Geography
{
    public class Citys : BaseDbModel
    {
        [Key]
        public int Id { get; set; }
        public string? CityCode { get; set; }
        public string? CityName { get; set; }
        public string? Pincode { get; set; }
        public string? Description { get; set; }
        public int? StateId { get; set; }
        [ForeignKey(nameof(StateId))]
        public State? State { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
    }
}
