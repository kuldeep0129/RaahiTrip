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
    }
}