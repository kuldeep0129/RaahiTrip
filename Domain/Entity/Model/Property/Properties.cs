using Domain.Entity.Common;
using Domain.Entity.Idnetity;
using Domain.Entity.Model.Master.Geography;
using Domain.Entity.Model.Vendor;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Property
{
    public class Properties : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        public string? userId { get; set; }
        [ForeignKey(nameof(userId))]
        public  ApplicationUser? User { get; set; }

        public int? PropertyTypeId { get; set; }
        [ForeignKey(nameof(PropertyTypeId))]
        public  PropertyType? PropertyType { get; set; }

        public int? DestinationId { get; set; }

        [ForeignKey(nameof(DestinationId))]
        public  Destinations? Destination { get; set; }

        [MaxLength(30)]
        public string? PropertyCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string PropertyName { get; set; } = string.Empty;

        [MaxLength(220)]
        public string? Slug { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [MaxLength(255)]
        public string AddressLine1 { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? AddressLine2 { get; set; }

        [Required]
        [MaxLength(15)]
        public string PostalCode { get; set; } = string.Empty;

        // Location
        [Column(TypeName = "decimal(9,6)")]
        public decimal? Latitude { get; set; }

        [Column(TypeName = "decimal(9,6)")]
        public decimal? Longitude { get; set; }

        // Check-in / Check-out
        public TimeSpan? CheckInTime { get; set; }

        public TimeSpan? CheckOutTime { get; set; }

        [Column(TypeName = "decimal(2,1)")]
        public decimal? StarRating { get; set; }

        // Approval
        [Required]
        [MaxLength(30)]
        public string ApprovalStatus { get; set; } = string.Empty;

        public DateTime? PublishedAt { get; set; }

        public string? LocationLink { get; set; }


       
    }
}
