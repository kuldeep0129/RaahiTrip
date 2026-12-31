using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain.Common.ConstrantEnums
{
    public enum ApiStausCode
    {
        [Description("Created")]
        Created = 201,
        [Description("Ok")]
        Ok = 200,
        [Description("Forbidden")]
        Forbidden = 403,
        [Description("BadRequest")]
        BadRequest = 400,
        [Description("UnAuthorized")]
        UnAuthorized = 401,
        [Description("NotFound")]
        NotFound = 404,
        [Description("Internal Server Error")]
        InternalServerError = 500,
        [Description("Not Method Impelmented")]
        NotMethodImpelmented = 501
    }


    public enum EntityStatusType
    {
        [Description("All")]
        All = 0,
        [Description("Active")]
        Active = 1,
        [Description("InActive")]
        InActive = 2,
    }
    public enum AccountType
    {
        Customer = 1,
        PropertyOwner = 2
    }

    public enum ApprovalStatusType
    {
        Accept = 1,
        Pending = 2,
        Rejected = 3
    }

    public enum BusinessEntityType
    {
        Individual = 1,
        Proprietorship = 2,
        LLP = 3,
        Pvt_Ltd = 4,
    }

    public enum VerficationStatusType
    {
        Accept = 1,
        Pending = 2,
        Rejected =3
    }

    public enum VendorBusinessType
    {
        Hotel = 1,
        Resort = 2,
        GuestHouse = 3,
        Homestay = 4,
        Dharamshala = 5,
        TentCamping = 6,
        Hostel = 7,
        Villa = 8,
        Apartment = 9,
        Lodge = 10,
        Other = 99
    }

    public enum PropertyContactType
    {
        Reception = 1,
        Reservation = 2,
        Manager = 3,
        Owner = 4,
        Support = 5,
        Emergency = 6,
        Other = 99
    }

    public enum PropertyApprovalStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3,
        UnderReview = 4,
        Suspended = 5
    }

    //Bookings
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BookingStatus
    {
        Pending = 1,
        PaymentPending = 2,
        Confirmed = 3,
        PartiallyConfirmed = 4,
        OnHold = 5,
        Failed = 6,
        Cancelled = 7,
        Completed = 8,
        NoShow = 9,
        Expired = 10
    }
    //Bookings
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BookingSource
    {
        Website = 1,
        AndroidApp = 2,
        IOSApp = 3,
        AdminPanel = 4,
        PartnerApi = 5,
        CallCenter = 6,
        WalkIn = 7
    }

    //BookingItems

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BookingItemStatus
    {
        Pending = 1,
        Confirmed = 2,
        Rejected = 3,
        Cancelled = 4,
        CheckedIn = 5,
        CheckedOut = 6,
        NoShow = 7,
        Completed = 8
    }

    //BookingGuests
    public enum BookingGuestType
    {
        PrimaryGuest = 1,
        Adult = 2,
        Child = 3,
        Infant = 4
    }

    //BookingItemAllocations
    public enum BookingAllocationStatus
    {
        Pending = 1,
        Assigned = 2,
        Reassigned = 3,
        Released = 4,
        Cancelled = 5
    }

    //BookingCancellations

    public enum BookingCancellationStatus
    {
        Requested = 1,
        UnderReview = 2,
        Approved = 3,
        Rejected = 4,
        RefundPending = 5,
        Refunded = 6,
        Closed = 7
    }

    //BookingCancellations
    public enum BookingCancellationReason
    {
        CustomerRequest = 1,
        ChangeOfPlans = 2,
        IncorrectBooking = 3,
        DuplicateBooking = 4,
        PaymentIssue = 5,
        PropertyUnavailable = 6,
        PropertyRejected = 7,
        ServiceIssue = 8,
        Other = 9
    }


    //BookingDocuments
    public enum BookingDocumentType
    {
        AadhaarCard = 1,
        Passport = 2,
        DrivingLicense = 3,
        VoterId = 4,
        PANCard = 5,
        GovernmentId = 6,
        BookingVoucher = 7,
        Invoice = 8,
        Other = 9
    }

    //BookingDocuments

    public enum BookingDocumentStatus
    {
        Pending = 1,
        Uploaded = 2,
        UnderVerification = 3,
        Verified = 4,
        Rejected = 5,
        Expired = 6
    }


    //BookingStatusHistory
    public enum BookingHistoryActorType
    {
        Customer = 1,
        PropertyOwner = 2,
        PropertyStaff = 3,
        Admin = 4,
        System = 5,
        PaymentGateway = 6,
        PartnerApi = 7
    }
}
