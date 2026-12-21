namespace Application.Dtos.Vendor
{
    public class VendorCommissionSettingDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? CommissionType { get; set; }
        public decimal? CommissionValue { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; }
    }
}
