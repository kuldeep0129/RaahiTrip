using Domain.Entity.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Property
{
    public class PropertyContacts : BaseDbModel
    {
        [Key]
        public int Id { get; set; }
        public int? PropertyId { get; set; }
        [ForeignKey(nameof(PropertyId))]
        public Properties? Properties { get; set; }

        public string? ContactName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? ContactType { get; set; }
        public bool IsPrimary { get; set; }
    }
}
