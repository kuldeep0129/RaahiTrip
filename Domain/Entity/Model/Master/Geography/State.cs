using Domain.Entity.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
