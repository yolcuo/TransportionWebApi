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
        // Transport Operations
        public const string TransportStatusUpdated = nameof(TransportStatusUpdated);
        public const string TransportActualDatesUpdated = nameof(TransportActualDatesUpdated);
        public const string TransportDistancesUpdated = nameof(TransportDistancesUpdated);

        // Transport Assignment
        public const string TransportAssignmentCreated = nameof(TransportAssignmentCreated);
        public const string TransportAssignmentStatusUpdated = nameof(TransportAssignmentStatusUpdated);

        // Price Calculation
        public const string PriceCalculated = nameof(PriceCalculated);

        // Transport Offer
        public const string TransportOfferCreated = nameof(TransportOfferCreated);
        public const string TransportOfferStatusUpdated = nameof(TransportOfferStatusUpdated);
        // Personnel
        public const string PersonnelRolesUpdated = nameof(PersonnelRolesUpdated);
        public const string PersonnelStatusUpdated = nameof(PersonnelStatusUpdated);
        public const string PersonnelAccountUpdated = nameof(PersonnelAccountUpdated);
        public const string PersonnelPasswordReset = nameof(PersonnelPasswordReset);

        // Role
        public const string RolePermissionsUpdated = nameof(RolePermissionsUpdated);
        // Transport Offer Document & Email
        public const string OfferDocumentCreated = nameof(OfferDocumentCreated);
        public const string OfferEmailProcessed = nameof(OfferEmailProcessed);
        public const string OfferEmailSent = nameof(OfferEmailSent);
        public const string OfferEmailFailed = nameof(OfferEmailFailed);
        public const string OfferEmailUnknown = nameof(OfferEmailUnknown);
        public const string OfferEmailStatusUpdated = nameof(OfferEmailStatusUpdated);
        public const string OfferEmailSending = nameof(OfferEmailSending);
        public const string OfferEmailPending = nameof(OfferEmailPending);
        // Field Validation
        public const string FieldRequired = nameof(FieldRequired);
        public const string InvalidFieldValue = nameof(InvalidFieldValue);

        // Business, validation and API localization
        public const string ActualDatesInFuture = nameof(ActualDatesInFuture);
        public const string AddressPricingSearchNotSupported = nameof(AddressPricingSearchNotSupported);
        public const string AddressRoleExists = nameof(AddressRoleExists);
        public const string AdminPermissionsImmutable = nameof(AdminPermissionsImmutable);
        public const string AssemblyNotSupported = nameof(AssemblyNotSupported);
        public const string AssignmentChangedRecalculate = nameof(AssignmentChangedRecalculate);
        public const string AssignmentHistoryExists = nameof(AssignmentHistoryExists);
        public const string AtLeastOneRole = nameof(AtLeastOneRole);
        public const string BirthDateFuture = nameof(BirthDateFuture);
        public const string BothDistancesRequired = nameof(BothDistancesRequired);
        public const string CalculatePriceFirst = nameof(CalculatePriceFirst);
        public const string CancellationDetailTooLong = nameof(CancellationDetailTooLong);
        public const string CancellationDetailsOnlyForCancellation = nameof(CancellationDetailsOnlyForCancellation);
        public const string CancellationReasonRequired = nameof(CancellationReasonRequired);
        public const string CannotManageOwnAccount = nameof(CannotManageOwnAccount);
        public const string CartCalculationOverflow = nameof(CartCalculationOverflow);
        public const string CatalogPriceNameImmutable = nameof(CatalogPriceNameImmutable);
        public const string CatalogVolumeWeightPositive = nameof(CatalogVolumeWeightPositive);
        public const string CityCountryChangeBlocked = nameof(CityCountryChangeBlocked);
        public const string CityDeleteBlocked = nameof(CityDeleteBlocked);
        public const string CityInvalidCountry = nameof(CityInvalidCountry);
        public const string CompanyAddressAlreadyAssigned = nameof(CompanyAddressAlreadyAssigned);
        public const string CompanyAddressMismatch = nameof(CompanyAddressMismatch);
        public const string CompanyInformationIncomplete = nameof(CompanyInformationIncomplete);
        public const string CompanyPickupDistanceRequired = nameof(CompanyPickupDistanceRequired);
        public const string CompleteAddressPricing = nameof(CompleteAddressPricing);
        public const string CorporateCompanyNameRequired = nameof(CorporateCompanyNameRequired);
        public const string CountryCodeExists = nameof(CountryCodeExists);
        public const string CountryCodeTwoLetters = nameof(CountryCodeTwoLetters);
        public const string CountryHasCities = nameof(CountryHasCities);
        public const string CountryHasCompanyAddresses = nameof(CountryHasCompanyAddresses);
        public const string CountryHasCustomerAddresses = nameof(CountryHasCustomerAddresses);
        public const string CountryHasTransportAddresses = nameof(CountryHasTransportAddresses);
        public const string CurrentAssignmentRequired = nameof(CurrentAssignmentRequired);
        public const string CurrentPasswordIncorrect = nameof(CurrentPasswordIncorrect);
        public const string CustomerContactRequired = nameof(CustomerContactRequired);
        public const string CustomerHasAddresses = nameof(CustomerHasAddresses);
        public const string CustomerHasTransports = nameof(CustomerHasTransports);
        public const string DeliveryAddressRequired = nameof(DeliveryAddressRequired);
        public const string DeliveryBeforePickup = nameof(DeliveryBeforePickup);
        public const string DialCodeRequiredForTelephone = nameof(DialCodeRequiredForTelephone);
        public const string DimensionsWeightPositive = nameof(DimensionsWeightPositive);
        public const string DistancesOutOfRange = nameof(DistancesOutOfRange);
        public const string DuplicateCode = nameof(DuplicateCode);
        public const string DuplicateName = nameof(DuplicateName);
        public const string DuplicatePermissions = nameof(DuplicatePermissions);
        public const string DuplicateRoles = nameof(DuplicateRoles);
        public const string DuplicateTransportCartLines = nameof(DuplicateTransportCartLines);
        public const string DuplicateValidityStart = nameof(DuplicateValidityStart);
        public const string ElevatorUnavailable = nameof(ElevatorUnavailable);
        public const string EmailBodyTooLong = nameof(EmailBodyTooLong);
        public const string EmailRequestIdInUse = nameof(EmailRequestIdInUse);
        public const string EmailSendingDisabled = nameof(EmailSendingDisabled);
        public const string ExactlyOneTariffRequired = nameof(ExactlyOneTariffRequired);
        public const string FieldNonNegative = nameof(FieldNonNegative);
        public const string FieldPositive = nameof(FieldPositive);
        public const string FixedServiceQuantityOne = nameof(FixedServiceQuantityOne);
        public const string GermanPostalCodeFormat = nameof(GermanPostalCodeFormat);
        public const string HistoricalAssignment = nameof(HistoricalAssignment);
        public const string InconsistentLocation = nameof(InconsistentLocation);
        public const string InconsistentProductPricing = nameof(InconsistentProductPricing);
        public const string IndividualFirstNameRequired = nameof(IndividualFirstNameRequired);
        public const string IndividualLastNameRequired = nameof(IndividualLastNameRequired);
        public const string InvalidActualDates = nameof(InvalidActualDates);
        public const string InvalidAdditionalFee = nameof(InvalidAdditionalFee);
        public const string InvalidAddressText = nameof(InvalidAddressText);
        public const string InvalidAddressTypeOrRole = nameof(InvalidAddressTypeOrRole);
        public const string InvalidAssemblyPrices = nameof(InvalidAssemblyPrices);
        public const string InvalidAssignmentStatusTransition = nameof(InvalidAssignmentStatusTransition);
        public const string InvalidAuthRequestHeader = nameof(InvalidAuthRequestHeader);
        public const string InvalidAuthRequestSecurity = nameof(InvalidAuthRequestSecurity);
        public const string InvalidCoordinates = nameof(InvalidCoordinates);
        public const string InvalidCreatedDateRange = nameof(InvalidCreatedDateRange);
        public const string InvalidCredentials = nameof(InvalidCredentials);
        public const string InvalidEmailContent = nameof(InvalidEmailContent);
        public const string InvalidOffer = nameof(InvalidOffer);
        public const string InvalidOfferOrEmailIdentity = nameof(InvalidOfferOrEmailIdentity);
        public const string InvalidOfferStatusTransition = nameof(InvalidOfferStatusTransition);
        public const string InvalidPermitResponsibility = nameof(InvalidPermitResponsibility);
        public const string InvalidPriceCalculation = nameof(InvalidPriceCalculation);
        public const string InvalidProductLine = nameof(InvalidProductLine);
        public const string InvalidServiceLine = nameof(InvalidServiceLine);
        public const string InvalidSession = nameof(InvalidSession);
        public const string InvalidSessionIdentity = nameof(InvalidSessionIdentity);
        public const string InvalidStatusOrDescription = nameof(InvalidStatusOrDescription);
        public const string InvalidTargetPickupDateRange = nameof(InvalidTargetPickupDateRange);
        public const string InvalidTransportDistances = nameof(InvalidTransportDistances);
        public const string InvalidTransportStatusTransition = nameof(InvalidTransportStatusTransition);
        public const string InvalidTransportTypeOrScope = nameof(InvalidTransportTypeOrScope);
        public const string InvalidValidityInterval = nameof(InvalidValidityInterval);
        public const string ItemCalculationOverflow = nameof(ItemCalculationOverflow);
        public const string LastAdministratorProtected = nameof(LastAdministratorProtected);
        public const string LatitudeOutOfRange = nameof(LatitudeOutOfRange);
        public const string LongitudeOutOfRange = nameof(LongitudeOutOfRange);
        public const string MethodNotAllowed = nameof(MethodNotAllowed);
        public const string NewPasswordMustDiffer = nameof(NewPasswordMustDiffer);
        public const string NumericValueOutOfRange = nameof(NumericValueOutOfRange);
        public const string OfferCannotBeSent = nameof(OfferCannotBeSent);
        public const string OfferDocumentAlreadyExists = nameof(OfferDocumentAlreadyExists);
        public const string OfferEmailErrorRecorded = nameof(OfferEmailErrorRecorded);
        public const string OfferPdfEmpty = nameof(OfferPdfEmpty);
        public const string OfferPdfGenerationFailed = nameof(OfferPdfGenerationFailed);
        public const string OfferPdfMissing = nameof(OfferPdfMissing);
        public const string OfferSnapshotInconsistent = nameof(OfferSnapshotInconsistent);
        public const string OfferSnapshotMissing = nameof(OfferSnapshotMissing);
        public const string OnlyNewTransportsDeletable = nameof(OnlyNewTransportsDeletable);
        public const string OnlyPersonnelRoleManageable = nameof(OnlyPersonnelRoleManageable);
        public const string OnlyUnknownEmailsResolvable = nameof(OnlyUnknownEmailsResolvable);
        public const string OsrmRouteMissing = nameof(OsrmRouteMissing);
        public const string OverlappingPricingIntervals = nameof(OverlappingPricingIntervals);
        public const string PageNumberInvalid = nameof(PageNumberInvalid);
        public const string PageSizeInvalid = nameof(PageSizeInvalid);
        public const string PasswordChangeRequired = nameof(PasswordChangeRequired);
        public const string PasswordInvalidCharacter = nameof(PasswordInvalidCharacter);
        public const string PasswordMaximumBytes = nameof(PasswordMaximumBytes);
        public const string PasswordMinimumLength = nameof(PasswordMinimumLength);
        public const string PasswordRequiredForAccount = nameof(PasswordRequiredForAccount);
        public const string PasswordsMismatch = nameof(PasswordsMismatch);
        public const string PermissionNotConfigured = nameof(PermissionNotConfigured);
        public const string PermissionsUnavailable = nameof(PermissionsUnavailable);
        public const string PersonnelAccountInconsistent = nameof(PersonnelAccountInconsistent);
        public const string PersonnelHasTransports = nameof(PersonnelHasTransports);
        public const string PersonnelNoLoginAccount = nameof(PersonnelNoLoginAccount);
        public const string PersonnelRoleRequired = nameof(PersonnelRoleRequired);
        public const string PickupAddressRequired = nameof(PickupAddressRequired);
        public const string PickupDeliveryDistanceRequired = nameof(PickupDeliveryDistanceRequired);
        public const string PostalCodeCityChangeBlocked = nameof(PostalCodeCityChangeBlocked);
        public const string PostalCodeDeleteBlocked = nameof(PostalCodeDeleteBlocked);
        public const string PostalCodeExists = nameof(PostalCodeExists);
        public const string PostalCodeInvalidCity = nameof(PostalCodeInvalidCity);
        public const string PostalCodeInvalidCountry = nameof(PostalCodeInvalidCountry);
        public const string PricingHistoryExists = nameof(PricingHistoryExists);
        public const string PricingInputsChangedRecalculate = nameof(PricingInputsChangedRecalculate);
        public const string PricingSearchNotSupported = nameof(PricingSearchNotSupported);
        public const string ProductQuantityInteger = nameof(ProductQuantityInteger);
        public const string ProductSaleOrRentalRequired = nameof(ProductSaleOrRentalRequired);
        public const string ProductTransactionNotSupported = nameof(ProductTransactionNotSupported);
        public const string RecalculateTransportPrice = nameof(RecalculateTransportPrice);
        public const string RecipientMustBelongToCustomer = nameof(RecipientMustBelongToCustomer);
        public const string RecordReferenced = nameof(RecordReferenced);
        public const string RefreshTokenMissing = nameof(RefreshTokenMissing);
        public const string RemoveTransportDetailsFirst = nameof(RemoveTransportDetailsFirst);
        public const string RentalDatesOnlyForRentals = nameof(RentalDatesOnlyForRentals);
        public const string RequestedPageTooLarge = nameof(RequestedPageTooLarge);
        public const string ReservedRoleCode = nameof(ReservedRoleCode);
        public const string ResolutionNoteRequired = nameof(ResolutionNoteRequired);
        public const string RoadRouteNotCalculated = nameof(RoadRouteNotCalculated);
        public const string RoleAssignedToPersonnel = nameof(RoleAssignedToPersonnel);
        public const string RoleCodeExists = nameof(RoleCodeExists);
        public const string RoleCodeInvalidCharacters = nameof(RoleCodeInvalidCharacters);
        public const string RoleNameExists = nameof(RoleNameExists);
        public const string RolesUnavailable = nameof(RolesUnavailable);
        public const string SearchNotSupported = nameof(SearchNotSupported);
        public const string SendOfferViaEmail = nameof(SendOfferViaEmail);
        public const string SmtpAcceptanceRequired = nameof(SmtpAcceptanceRequired);
        public const string SystemRoleNotDeactivatable = nameof(SystemRoleNotDeactivatable);
        public const string SystemRoleNotDeletable = nameof(SystemRoleNotDeletable);
        public const string TelephoneRequiredForDialCode = nameof(TelephoneRequiredForDialCode);
        public const string TextTooLong = nameof(TextTooLong);
        public const string TransportClosed = nameof(TransportClosed);
        public const string TransportLinesManagedByCalculation = nameof(TransportLinesManagedByCalculation);
        public const string UnresolvedEmailSubmission = nameof(UnresolvedEmailSubmission);
        public const string UnresolvedOfferEmail = nameof(UnresolvedOfferEmail);
        public const string UnsupportedMediaType = nameof(UnsupportedMediaType);
        public const string UseResetPassword = nameof(UseResetPassword);
        public const string UsernameExists = nameof(UsernameExists);
        public const string UsernamePasswordTogether = nameof(UsernamePasswordTogether);
        public const string UsernameTooLong = nameof(UsernameTooLong);
        public const string UsernameWhitespace = nameof(UsernameWhitespace);
        public const string ValidRentalDatesRequired = nameof(ValidRentalDatesRequired);
        public const string VolumeDimensionsMismatch = nameof(VolumeDimensionsMismatch);
        public const string TransportStatusForbidden = nameof(TransportStatusForbidden);
        public const string OfferStatusForbidden = nameof(OfferStatusForbidden);
        public const string RoleManageForbidden = nameof(RoleManageForbidden);
        public const string OnlyAdminResolveEmail = nameof(OnlyAdminResolveEmail);
        public const string PersonnelManageForbidden = nameof(PersonnelManageForbidden);
        public const string PersonnelManagementNotAllowed = nameof(PersonnelManagementNotAllowed);
    }
}