using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Booking
{
    public class AssignRoomDto
    {
        [Range(1, int.MaxValue)]
        public int BookingItemId { get; set; }

        [Range(1, long.MaxValue)]
        public long InventoryUnitId { get; set; }

        // Khali chhodo to item ki check-in / check-out dates lagengi
        public DateTime? AssignedFrom { get; set; }
        public DateTime? AssignedTo { get; set; }
    }

    public class BookingAllocationResponseDto
    {
        public int Id { get; set; }
        public int BookingItemId { get; set; }
        public long InventoryUnitId { get; set; }
        public string UnitCode { get; set; } = string.Empty;
        public string UnitName { get; set; } = string.Empty;
        public string? FloorOrZone { get; set; }
        public DateTime AssignedFrom { get; set; }
        public DateTime AssignedTo { get; set; }
        public string AllocationStatus { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
