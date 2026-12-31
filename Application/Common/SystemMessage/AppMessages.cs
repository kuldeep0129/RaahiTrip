namespace Application.Common.SystemMessage
{
    public static class AppMessages
    {
        public const string RecordCreated = "Record created successfully.";
        public const string RecordUpdated = "Record updated successfully.";
        public const string RecordDeleted = "Record deleted successfully.";

        public const string RecordNotFound = "Record not found.";
        public const string SomethingWentWrong = "Something went wrong.";
        public const string Unauthorized = "You are not authorized.";

        public const string LoginSuccess = "Login successful.";
        public const string InvalidCredentials = "Invalid email or password.";
        public const string RegistrationSuccess = "Registration successful.";
        public const string EmailAlreadyExists = "This email is already registered.";

        public const string OtpSentGeneric = "If this email can be registered, a verification code has been sent.";
        public const string InvalidOrExpiredOtp = "The verification code is invalid or has expired.";
        public const string InvalidRegistrationToken = "Registration session is invalid or has expired. Please start again.";
        public const string RegistrationAlreadyCompleted = "This registration was already completed.";
        public const string TermsNotAccepted = "You must accept the terms and conditions.";
        public const string PasswordRequired = "Password is required for email registration.";
        public const string PasswordMismatch = "Password and confirm password do not match.";
        public const string PasswordNotAllowedForSocial = "Password must not be sent for Google/Facebook registration.";
        public const string InvalidDateOfBirth = "Date of birth is not valid.";

        public const string InvalidExternalToken = "The social login token is invalid or has expired.";
        public const string ExternalEmailMissing = "Your social account did not share an email address. Please register with email instead.";
        public const string ExternalProviderUnavailable = "Unable to verify with the social provider right now. Please try again.";
        public const string ExternalNotRegistered = "No account found for this social login. Please register first.";
        public const string ExternalEmailUsesPassword = "An account with this email already exists. Please log in with your email and password.";

        public const string InvalidRefreshToken = "Refresh token is invalid or has expired. Please log in again.";
        public const string AccountLocked = "Too many failed attempts. Please try again later.";
        public const string AccountDisabled = "This account is disabled.";
        public const string EmailSendFailed = "We could not send the email right now. Please try again shortly.";
        // ---------------- Forgot / Reset / Change password ----------------
        public const string PasswordResetOtpSentGeneric = "If an account exists for this email, a verification code has been sent.";
        public const string InvalidResetToken = "Your password reset session is invalid or has expired. Please start again.";
        public const string PasswordResetSuccess = "Your password has been reset successfully. Please log in with your new password.";
        public const string PasswordChangeSuccess = "Your password has been changed successfully.";
        public const string CurrentPasswordIncorrect = "Current password is incorrect.";
        public const string NewPasswordSameAsCurrent = "New password must be different from your current password.";
        public const string SocialAccountHasNoPassword = "This account signs in with Google or Facebook and has no password to change.";

        public const string RequestBodyNull = "Request Body Null..";
        public const string InvalidId = "Invalid Id.";
        public const string RecordFetchSuccess = "Required Fetch Successfully..";
        public const string InvalidPaginationParemeters = "Invalid pagination parameters.";

        public const string InvalidStateData = "State code (max 10), state name (max 100) and a valid description (max 500) are required.";
        public const string InvalidCountry = "Please select a valid country.";
        public const string StateAlreadyExists = "State code or name already exists in this country.";
        public const string InvalidCountryData = "Country code (max 10), name (max 100), currency code (3 letters) and a valid description (max 500) are required.";
        public const string CountryAlreadyExists = "Country code or name already exists.";
        public const string InvalidCityData = "Please enter a valid city code, name, pincode, description, latitude and longitude.";
        public const string InvalidState = "Please select a valid state.";
        public const string CityAlreadyExists = "City code or name already exists in this state.";

        public const string InvalidDestinationName = "Destination name is required (max 150 characters).";
        public const string InvalidCity = "Please select a valid city.";
        public const string InvalidParentDestination = "Please select a valid parent destination.";
        public const string DestinationAlreadyExists = "Destination already exists in this city.";
        public const string InvalidDestination = "Please select a valid destination.";
        public const string InvalidMediaFile = "Only JPG, PNG, WEBP (max 5 MB) or MP4 (max 50 MB) files are allowed.";
        public const string InvalidDisplayOrder = "Display order must be between 0 and 1000.";
        public const string InvalidEventData = "Event name (max 200), code (max 50) and valid start/end dates are required.";
        public const string EventCodeAlreadyExists = "Event code already exists.";



        // ---------------- UserDetails / UserAddress ----------------
        public const string InvalidUserDetailsData = "First name (max 100), last name (max 100), display name (max 200), gender, language and 2-letter country code must be valid.";
        public const string InvalidProfileImageUrl = "Profile image URL must be a valid https URL.";
        public const string UserDetailsAlreadyExists = "User details already exist. Please try again.";
        public const string CannotChangeOwnStatus = "You cannot change the status of your own account.";
        public const string InvalidAddressData = "Address line 1 is required (max 255) and address line 2 can have max 255 characters.";
        public const string InvalidLocation = "Please select a valid country, state and city combination.";
        public const string AddressLimitReached = "You can keep up to 5 active addresses.";
        // ---------------- Vendor ----------------
        public const string InvalidVendorData = "Vendor name (max 100), business type, mobile (+91...), GST number, address (max 500), gender, language and country code must be valid.";
        public const string InvalidVendorDocument = "Please select a valid document type and verification status.";
        public const string DocumentFileRequired = "Document file is required.";
        public const string InvalidDocumentFile = "Only JPG, PNG, WEBP (max 5 MB) or PDF (max 10 MB) files are allowed.";
        public const string InvalidBankData = "Account holder name, bank name, valid IFSC code and account number (9-18 digits) are required.";
        public const string BankAccountLimitReached = "You can keep up to 3 active bank accounts.";
        public const string InvalidCommissionData = "Commission type, value (percentage max 100) and a valid date range are required.";
        public const string CommissionOverlap = "Another active commission already exists for this date range.";
        public const string PropertyTypeAlreadyExists = "This PropertyType is Already Exits.";
        public const string InvalidPropertyType = "Invalid Property Type Data.";

        // Vendor Document Approval
        public const string InvalidDocumentApproval = "Please select a valid document approval status.";
        public const string DocumentApprovalUpdated = "Vendor document approval status updated successfully.";

        public const string InvalidPropertyData = "Property name (max 200), address, postal code, location, timings, star rating (0-5) and https location link must be valid.";
        public const string PropertyAlreadyExists = "This property already exists in this destination.";
        public const string VendorNotAvailable = "An active vendor profile is required to add a property.";
        public const string PropertyNotPending = "Only pending properties can be approved or rejected.";
        public const string PropertyApproved = "Property approved successfully.";
        public const string PropertyRejected = "Property rejected successfully.";

        // ---------------- Property Media ----------------

        public const string InvalidPropertyMedia = "Please provide a valid property and media file.";
        public const string PropertyMediaFileRequired = "Property media file is required.";
        public const string PropertyMediaFileSizeExceeded = "Property media file size cannot exceed 20 MB.";
        public const string InvalidPropertyMediaFile = "Only valid image and video files are allowed.";
        public const string PropertyMediaUploaded = "Property media uploaded successfully.";
        public const string PropertyMediaUpdated = "Property media updated successfully.";
        public const string PropertyMediaDeleted = "Property media deleted successfully.";
        public const string PropertyMediaPrimaryUpdated = "Primary property media updated successfully.";
        public const string PropertyMediaOrderUpdated = "Property media display order updated successfully.";
        public const string PropertyMediaNotFound = "Property media not found.";
        public const string PropertyMediaUnauthorized = "You are not authorized to manage this property's media.";
        public const string InvalidPropertyMediaOrder = "Display order must be a valid non-negative number.";
        public const string DuplicatePropertyMediaId = "Duplicate media Id found.";
        public const string PropertyMediaListMismatch = "Media list does not match this property.";
        public const string PropertyNotAvailableForCustomer = "This property is not available.";
        public const string PropertyMediaFetchSuccess = "Property media fetched successfully.";
        public const string PropertyPrimaryMediaNotFound = "Primary property media not found.";
        public const string PropertyMediaListFetchSuccess = "Property media list fetched successfully.";

        public const string AmenityCreated = "Amenity created successfully.";
        public const string AmenityUpdated = "Amenity updated successfully.";
        public const string AmenityStatusUpdated = "Amenity status updated successfully.";
        public const string AmenityFetched = "Amenity fetched successfully.";
        public const string AmenityListFetched = "Amenities fetched successfully.";

        public const string AmenityNotFound = "Amenity not found.";
        public const string AmenityAlreadyExists = "Amenity with this name or code already exists.";
        public const string InvalidAmenity = "Please provide valid amenity details.";
        public const string InvalidAmenityIds = "One or more selected amenities are invalid or inactive.";

        public const string PropertyNotFound = "Property not found.";
        public const string PropertyUnauthorized = "You are not authorized to manage this property.";
        public const string PropertyAmenitiesUpdated = "Property amenities updated successfully.";
        public const string PropertyAmenitiesFetched = "Property amenities fetched successfully.";

        public const string DuplicateAmenityIds = "Duplicate amenity IDs are not allowed.";


        // ---------------- Property Policy ----------------

        public const string InvalidPropertyPolicy ="Policy type (max 50), policy title (max 150) and policy description (max 4000 characters) are required.";
        public const string PropertyPolicyAlreadyExists ="A policy with this type and title already exists for this property.";
        public const string PropertyPolicyCreated ="Property policy created successfully.";
        public const string PropertyPolicyUpdated ="Property policy updated successfully.";

        // ---------------- Property Contact ----------------
        public const string InvalidPropertyContact = "Contact name (max 100), phone (+91...), valid email (optional, max 256) and contact type are required.";
        public const string PropertyContactAlreadyExists = "This contact already exists for this property.";
        public const string PropertyContactConflict = "The contact was changed by another request. Please refresh and try again.";
        public const string PrimaryContactNotFound = "Primary contact not found.";

        public const string InvalidCancellationPolicy = "Policy name, type and 1 to 10 valid refund rules are required.";
        public const string CancellationPolicyAlreadyExists = "A cancellation policy with this name already exists.";
        public const string InvalidCancellationRule = "Hours must be unique, refund 0-100, penalty and priority cannot be negative, and earlier cancellation cannot get a lower refund (max 10 rules).";

        public const string InvalidRatePlan = "Rate plan name, meal plan and a valid minimum/maximum nights are required.";
        public const string InvalidRoomType = "Please select a valid room type.";
        public const string InvalidCancellationPolicySelected = "Please select a valid cancellation policy.";
        public const string RatePlanAlreadyExists = "A rate plan with this name already exists for this room type.";
        public const string DailyPriceAlreadyExists = "Prices already exist for some of these dates. Use bulk update.";
        public const string InvalidDailyPrice = "Please enter valid price, tax and minimum stay values.";
        public const string InvalidDateRange = "Please select a valid date range.";
        public const string InvalidGuestCount = "Please enter a valid number of adults and children.";
        public const string StayLengthNotAllowed = "This stay length is not allowed for the selected rate.";
        public const string StayNotAvailable = "This rate is not available for all selected dates.";
        public const string InvalidBookingData = "Please enter valid booking details.";
        public const string BookingCannotBeChanged = "This booking can no longer be changed.";
        public const string InvalidStatusChange = "This booking status change is not allowed.";
        // ---------------- Booking Guests ----------------
        public const string InvalidGuestData = "Please enter a valid guest name and age. Primary guest needs a phone number.";
        public const string InvalidGuestId = "Please enter a valid ID type and ID number.";
        public const string PrimaryGuestExists = "A primary guest is already added.";
        public const string GuestLimitReached = "Guest limit for this booking item is reached.";
        public const string GuestsCannotBeChanged = "Guest details can no longer be changed.";
        public const string GuestDetailsNotAvailable = "Guest details are available after the booking is confirmed.";

        // ---------------- Booking Cancellation / Allocation / Document ----------------
        public const string BookingCannotBeCancelled = "This booking cannot be cancelled.";
        public const string CancellationAlreadyExists = "A cancellation request already exists for this booking.";
        public const string CancellationRequested = "Cancellation request submitted successfully.";
        public const string CancellationProcessed = "Cancellation request updated successfully.";
        public const string InvalidCancellationStatusChange = "This cancellation status change is not allowed.";
        public const string InvalidRefundAmount = "Refund amount cannot be more than the paid amount.";
        public const string RoomAssigned = "Room assigned successfully.";
        public const string AllocationNotAllowed = "Rooms can be assigned only to confirmed bookings.";
        public const string InvalidAllocationDates = "Allocation dates must be within the stay dates.";
        public const string RoomUnitNotAvailable = "The selected room is not available.";
        public const string AllocationLimitReached = "All rooms for this booking item are already assigned.";
        public const string AllocationCannotBeRemoved = "This room allocation can no longer be removed.";
        public const string InvalidDocumentType = "Only booking voucher or invoice can be generated.";
        public const string DocumentNotAllowed = "Documents are not available for this booking.";
        public const string DocumentAlreadyExists = "This document already exists for the booking.";
        public const string DocumentDownloadFailed = "Could not download the document. Please try again.";

    }
}