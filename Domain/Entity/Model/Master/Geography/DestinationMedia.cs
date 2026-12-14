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
    public class DestinationMedia : BaseDbModel
    {
        [Key]
        public int Id { get; set; }
        public int? DestinationId { get; set; }
        [ForeignKey(nameof(DestinationId))]
        public Destinations Destinations { get; set; }
        public string? MediaType { get; set; }
        public string? DestinationName { get; set; }
        public string? FilePath { get; set; }
        public int? DisplayOrder { get; set; }
    }
}
