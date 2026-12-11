namespace TransportionWebApi.Core.Constants
{
    public static class ApiMessageKeys
    {
        public const string Success = nameof(Success);

        public const string ValidationFailed = nameof(ValidationFailed);

        public const string InvalidRequestValue = nameof(InvalidRequestValue);

        public const string UnexpectedError = nameof(UnexpectedError);

        public const string Unauthorized = nameof(Unauthorized);

        public const string Forbidden = nameof(Forbidden);

        public const string NotFound = nameof(NotFound);

        public const string Conflict = nameof(Conflict);

        public const string TooManyRequests = nameof(TooManyRequests);

        public const string UnsupportedLanguage = nameof(UnsupportedLanguage);

        public const string LanguagePreferenceUpdated =
            nameof(LanguagePreferenceUpdated);

        public const string InvalidPersonnelIdentity =
            nameof(InvalidPersonnelIdentity);

        public const string PersonnelAccountUnavailable =
            nameof(PersonnelAccountUnavailable);

        public const string LoginSuccessful = nameof(LoginSuccessful);

        public const string LogoutSuccessful = nameof(LogoutSuccessful);

        public const string TokenRefreshed = nameof(TokenRefreshed);

        public const string PasswordChanged = nameof(PasswordChanged);
        public const string DuplicateRecord = nameof(DuplicateRecord);

        public const string DatabaseConstraintViolation =
            nameof(DatabaseConstraintViolation);

        public const string TransactionConflict =
            nameof(TransactionConflict);

        public const string ConcurrencyConflict =
            nameof(ConcurrencyConflict);

        // Dashboard
        public const string InvalidEndDate =
            nameof(InvalidEndDate);

        public const string InvalidStartDate =
            nameof(InvalidStartDate);

        public const string InvalidDateRangeOrder =
            nameof(InvalidDateRangeOrder);

        public const string DateRangeTooLong =
            nameof(DateRangeTooLong);

        public const string UpcomingDaysOutOfRange =
            nameof(UpcomingDaysOutOfRange);

        public const string UpcomingLimitOutOfRange =
            nameof(UpcomingLimitOutOfRange);

        // CRUD
        public const string RecordCreated = nameof(RecordCreated);

        public const string RecordUpdated = nameof(RecordUpdated);

        public const string RecordDeleted = nameof(RecordDeleted);
        public const string EntityNotFound = nameof(EntityNotFound);
    }
}