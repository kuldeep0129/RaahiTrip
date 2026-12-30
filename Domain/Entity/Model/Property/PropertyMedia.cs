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
    public class PropertyMedia : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int? PropertyId { get; set; }

        [ForeignKey(nameof(PropertyId))]
        public Properties? Property { get; set; }

        [MaxLength(30)]
        public string? MediaType { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? FilePath { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? PublicId { get; set; }

        [MaxLength(20)]
        public string? FileType { get; set; }

        [MaxLength(250)]
        public string? Caption { get; set; }

        public bool IsPrimary { get; set; }

        public int? DisplayOrder { get; set; }
    }
}
