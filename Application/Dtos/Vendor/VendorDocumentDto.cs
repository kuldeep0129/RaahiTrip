namespace Application.Dtos.Vendor
{
    public class VendorDocumentDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? DocumentType { get; set; }
        public string? FilePath { get; set; }
        public string? VerificationStatus { get; set; }
        public string? VerifiedBy { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
