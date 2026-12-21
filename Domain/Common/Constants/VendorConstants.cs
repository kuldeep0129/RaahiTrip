namespace Domain.Common.Constants
{
    public static class ApprovalStatuses
    {
        public const string Pending = "Pending";
        public const string Approved = "Approved";
        public const string Rejected = "Rejected";

        public static readonly string[] All = { Pending, Approved, Rejected };
    }

    public static class VerificationStatuses
    {
        public const string Pending = "Pending";
        public const string Verified = "Verified";
        public const string Rejected = "Rejected";

        public static readonly string[] All = { Pending, Verified, Rejected };
    }

    public static class CommissionTypes
    {
        public const string Percentage = "Percentage";
        public const string Fixed = "Fixed";

        public static readonly string[] All = { Percentage, Fixed };
    }

    public static class BusinessTypes
    {
        public static readonly string[] All =
        {
            "Individual", "Proprietorship", "Partnership", "LLP", "PrivateLimited", "PublicLimited"
        };
    }

    public static class VendorDocumentTypes
    {
        public static readonly string[] All =
        {
            "PAN", "Aadhaar", "GSTCertificate", "CancelledCheque", "BusinessRegistration", "AddressProof"
        };
    }
}
