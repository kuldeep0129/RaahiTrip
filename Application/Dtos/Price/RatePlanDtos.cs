using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Price
{
    public class SaveRatePlanDto
    {
        public long RoomTypeId { get; set; }
        public string RatePlanName { get; set; } = string.Empty;
        public string MealPlan { get; set; } = string.Empty;
        public bool Refundable { get; set; }
        public int? CancellationPolicyId { get; set; }
        public short MinimumNights { get; set; } = 1;
        public short? MaximumNights { get; set; }
    }

    public class RatePlanResponseDto : SaveRatePlanDto
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
    }

    public class DailyPriceRangeDto
    {
        public int RatePlanId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal BasePrice { get; set; }
        public decimal ExtraAdultPrice { get; set; }
        public decimal ExtraChildPrice { get; set; }
        public decimal TaxPercentage { get; set; }
        public bool IsClosed { get; set; }
        public short MinimumStay { get; set; } = 1;
    }

    public class DailyPriceResponseDto
    {
        public int Id { get; set; }
        public int RatePlanId { get; set; }
        public DateTime PriceDate { get; set; }
        public decimal BasePrice { get; set; }
        public decimal ExtraAdultPrice { get; set; }
        public decimal ExtraChildPrice { get; set; }
        public decimal TaxPercentage { get; set; }
        public bool IsClosed { get; set; }
        public short MinimumStay { get; set; }
    }

    public class NightPriceDto
    {
        public DateTime Date { get; set; }
        public decimal BasePrice { get; set; }
        public decimal ExtraCharges { get; set; }
        public decimal ExtraAdultPrice { get; set; }
        public decimal ExtraChildPrice { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; }
    }

    public class StayPriceDto
    {
        public int RatePlanId { get; set; }
        public int Nights { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal GrandTotal { get; set; }
        public List<NightPriceDto> Breakup { get; set; } = new();
    }
}
