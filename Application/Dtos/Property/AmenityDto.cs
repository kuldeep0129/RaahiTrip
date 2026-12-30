using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Property
{
    public class CreateAmenityDto
    {
        [Required]
        [StringLength(100)]
        public string AmenityName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string AmenityCode { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Icon { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;
    }

    public class UpdateAmenityDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string AmenityName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Icon { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;
    }

    public class UpdateAmenityStatusDto
    {
        [Required]
        public int Id { get; set; }

        public bool IsActive { get; set; }
    }

    public class GetAmenityByIdDto
    {
        public int Id { get; set; }
        public string AmenityName { get; set; } = string.Empty;
        public string AmenityCode { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public string Category { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class GetAmenityListDto
    {
        public int Id { get; set; }
        public string AmenityName { get; set; } = string.Empty;
        public string AmenityCode { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public string Category { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class GetActiveAmenityDto
    {
        public int Id { get; set; }
        public string AmenityName { get; set; } = string.Empty;
        public string AmenityCode { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public string Category { get; set; } = string.Empty;
    }

    public class UpdatePropertyAmenitiesDto
    {
        [Required]
        public int PropertyId { get; set; }

        public List<int> AmenityIds { get; set; } = new();
    }


    public class GetPropertyAmenityDto
    {
        public int AmenityId { get; set; }
        public string AmenityName { get; set; } = string.Empty;
        public string AmenityCode { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public string Category { get; set; } = string.Empty;
    }
}
