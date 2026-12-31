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
    public class PropertyAmenity : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        public int? PropertyId { get; set; }
        [ForeignKey(nameof(PropertyId))]
        public Properties? Properties { get; set; } = null!;

        public int? AmenityId { get; set; }
        [ForeignKey(nameof(AmenityId))]
        public Amenity? Amenity { get; set; } = null!;
    }
}
