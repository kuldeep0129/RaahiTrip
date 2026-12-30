
using System.ComponentModel.DataAnnotations;

namespace Application.Features.Request.Inventory
{
    public class AccommodationTypeRequest
    {
        [Required]
        [StringLength(100)]
        public string TypeName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string TypeCode { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(UNIT|QUANTITY)$",
            ErrorMessage = "InventoryMode must be UNIT or QUANTITY.")]
        public string InventoryMode { get; set; } = string.Empty;
    }
}
