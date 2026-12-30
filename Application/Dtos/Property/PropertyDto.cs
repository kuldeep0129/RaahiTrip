using Domain.Common.ConstrantEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Property
{
    public class CreatePropertyDto
    {
        public string? UserId { get; set; }          // sirf Admin ke liye (kis vendor ki property)
        public int PropertyTypeId { get; set; }
        public int DestinationId { get; set; }
        public string PropertyName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }
        public string PostalCode { get; set; } = string.Empty;
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public TimeSpan? CheckInTime { get; set; }   // "14:00:00"
        public TimeSpan? CheckOutTime { get; set; }  // "11:00:00"
        public decimal? StarRating { get; set; }
        public string? LocationLink { get; set; }
    }

    public class UpdatePropertyDto : CreatePropertyDto
    {
        public int Id { get; set; }
    }

    public class ApprovePropertyDto
    {
        public int Id { get; set; }
        public ApprovalStatusType Status { get; set; }         
    }

    public class PropertyResponseDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public int? PropertyTypeId { get; set; }
        public string? PropertyTypeName { get; set; }
        public int? DestinationId { get; set; }
        public int? DestinationName { get; set; }
        public string? PropertyCode { get; set; }
        public string PropertyName { get; set; } = string.Empty;
        public string? Slug { get; set; }
        public string? Description { get; set; }
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }
        public string PostalCode { get; set; } = string.Empty;
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public TimeSpan? CheckInTime { get; set; }
        public TimeSpan? CheckOutTime { get; set; }
        public decimal? StarRating { get; set; }
        public string ApprovalStatus { get; set; } = string.Empty;
        public DateTime? PublishedAt { get; set; }
        public string? LocationLink { get; set; }
        public bool IsActive { get; set; }
    }

    public class VendorPropertyGroupDto
    {
        public int VendorId { get; set; }
        public string? UserId { get; set; }
        public string? VendorName { get; set; }
        public string? VendorCode { get; set; }
        public string? MobileNo { get; set; }
        public string? Email { get; set; }
        public int TotalProperties { get; set; }
        public List<PropertyResponseDto> Properties { get; set; } = new();
    }
}
