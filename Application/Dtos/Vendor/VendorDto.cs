namespace Application.Dtos.Vendor
{
    public class VendorDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? BusinessType { get; set; }
        public string? GSTNumber { get; set; }
        public string? ApprovalStatus { get; set; }
        public string? BusinessAddress { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
