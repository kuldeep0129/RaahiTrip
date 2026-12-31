using Domain.Entity.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Property
{
    public class Amenity : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        public string AmenityName { get; set; } = string.Empty;

        public string AmenityCode { get; set; } = string.Empty;

        public string? Icon { get; set; }

        public string Category { get; set; } = string.Empty;

        public ICollection<PropertyAmenity> PropertyAmenities { get; set; } = new List<PropertyAmenity>();
    }
}
