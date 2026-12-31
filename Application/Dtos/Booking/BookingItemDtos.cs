using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Booking
{
    public class BookingItemResponseDto
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int PropertyId { get; set; }
        public string PropertyName { get; set; } = string.Empty;
        public long RoomTypeId { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public int RatePlanId { get; set; }
        public string RatePlanName { get; set; } = string.Empty;
        public string MealPlan { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public short Adults { get; set; }
        public short Children { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string ItemStatus { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    // Detail API ke liye
    public class BookingItemDetailDto : BookingItemResponseDto
    {
        public List<BookingItemNightDto> Nights { get; set; } = new();
        public List<BookingItemGuestDto> Guests { get; set; } = new();
        public List<BookingItemAllocationDto> Allocations { get; set; } = new();
    }

    public class BookingItemNightDto
    {
        public DateTime StayDate { get; set; }
        public decimal BasePrice { get; set; }
        public decimal ExtraAdultPrice { get; set; }
        public decimal ExtraChildPrice { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    // IDNumberEncrypted jaan-boojh kar expose nahi kiya
    public class BookingItemGuestDto
    {
        public int Id { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public string GuestType { get; set; } = string.Empty;
        public short? Age { get; set; }
        public string? Gender { get; set; }
        public string? Phone { get; set; }
    }

    public class BookingItemAllocationDto
    {
        public long InventoryUnitId { get; set; }
        public string UnitCode { get; set; } = string.Empty;
        public string UnitName { get; set; } = string.Empty;
        public DateTime AssignedFrom { get; set; }
        public DateTime AssignedTo { get; set; }
    }
}
