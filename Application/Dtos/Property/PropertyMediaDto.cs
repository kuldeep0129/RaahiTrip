using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Property
{
    public class UploadPropertyMediaDto
    {
        [Range(1, int.MaxValue)]
        public int PropertyId { get; set; }

        public IFormFile? File { get; set; }

        [MaxLength(250)]
        public string? Caption { get; set; }

        public bool IsPrimary { get; set; }
    }

    public class UpdatePropertyMediaDto
    {
        public int Id { get; set; }

        [MaxLength(250)]
        public string? Caption { get; set; }
    }

    public class UpdatePrimaryPropertyMediaDto
    {
        public int Id { get; set; }

        public int PropertyId { get; set; }
    }

    public class UpdatePropertyMediaOrderDto
    {
        public int PropertyId { get; set; }

        public List<PropertyMediaOrderItemDto> Items { get; set; } = new();
    }

    public class PropertyMediaOrderItemDto
    {
        public int Id { get; set; }

        public int DisplayOrder { get; set; }
    }

    public class PropertyMediaResponseDto
    {
        public int Id { get; set; }

        public int PropertyId { get; set; }

        public string MediaType { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public string? Caption { get; set; }

        public bool IsPrimary { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; }
    }
}
