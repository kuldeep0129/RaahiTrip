namespace Application.Dtos.Vendor
{
    public class VendorBankAccountDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? AccountHolderName { get; set; }
        public string? MaskedAccountNumber { get; set; }
        public string? IFSCCode { get; set; }
        public string? BankName { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsVerified { get; set; }
        public bool IsActive { get; set; }
    }
}
