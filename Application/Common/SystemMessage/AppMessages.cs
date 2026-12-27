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
    }
}