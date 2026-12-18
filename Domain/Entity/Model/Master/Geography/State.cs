using Domain.Entity.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Model.Master.Geography
{
    public class State : BaseDbModel
    {
        [Key]
        public int Id { get; set; }
        public string? StateCode { get; set; }
        public string? StateName { get; set; }
        public string? Description { get; set; }
        public int? CountryId { get; set; }
        [ForeignKey(nameof(CountryId))]
        public Country? Country { get; set; }
    }
}
