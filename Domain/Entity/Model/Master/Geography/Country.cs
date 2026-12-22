using Domain.Entity.Common;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entity.Model.Master.Geography
{
    public class Country : BaseDbModel
    {
        [Key]
        public int Id { get; set; }
        public string? CountryCode { get; set; }
        public string? CountryName { get; set; }
        public string? CurrencyCode { get; set; }
        public string? Description { get; set; }

    }
}
