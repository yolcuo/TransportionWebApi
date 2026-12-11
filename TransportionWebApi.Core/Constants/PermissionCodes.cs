namespace TransportionWebApi.Core.Constants
{
    public static class PermissionCodes
    {
        // Personnel
        public const string PersonnelView = "PERSONNEL_VIEW";
        public const string PersonnelCreate = "PERSONNEL_CREATE";
        public const string PersonnelUpdate = "PERSONNEL_UPDATE";
        public const string PersonnelDelete = "PERSONNEL_DELETE";
        public const string PersonnelManageRoles = "PERSONNEL_MANAGE_ROLES";
        public const string PersonnelManageStatus = "PERSONNEL_MANAGE_STATUS";
        public const string PersonnelManageAccount = "PERSONNEL_MANAGE_ACCOUNT";
        public const string PersonnelResetPassword = "PERSONNEL_RESET_PASSWORD";

        // Role
        public const string RoleView = "ROLE_VIEW";
        public const string RoleCreate = "ROLE_CREATE";
        public const string RoleUpdate = "ROLE_UPDATE";
        public const string RoleDelete = "ROLE_DELETE";
        public const string RoleManagePermissions = "ROLE_MANAGE_PERMISSIONS";

        // Permission
        public const string PermissionView = "PERMISSION_VIEW";

        // Country
        public const string CountryView = "COUNTRY_VIEW";
        public const string CountryCreate = "COUNTRY_CREATE";
        public const string CountryUpdate = "COUNTRY_UPDATE";
        public const string CountryDelete = "COUNTRY_DELETE";

        // City
        public const string CityView = "CITY_VIEW";
        public const string CityCreate = "CITY_CREATE";
        public const string CityUpdate = "CITY_UPDATE";
        public const string CityDelete = "CITY_DELETE";

        // Postal Code
        public const string PostalCodeView = "POSTAL_CODE_VIEW";
        public const string PostalCodeCreate = "POSTAL_CODE_CREATE";
        public const string PostalCodeUpdate = "POSTAL_CODE_UPDATE";
        public const string PostalCodeDelete = "POSTAL_CODE_DELETE";

        // Customer
        public const string CustomerView = "CUSTOMER_VIEW";
        public const string CustomerCreate = "CUSTOMER_CREATE";
        public const string CustomerUpdate = "CUSTOMER_UPDATE";
        public const string CustomerDelete = "CUSTOMER_DELETE";

        // Customer Address
        public const string CustomerAddressView = "CUSTOMER_ADDRESS_VIEW";
        public const string CustomerAddressCreate = "CUSTOMER_ADDRESS_CREATE";
        public const string CustomerAddressUpdate = "CUSTOMER_ADDRESS_UPDATE";
        public const string CustomerAddressDelete = "CUSTOMER_ADDRESS_DELETE";

        // Company
        public const string CompanyView = "COMPANY_VIEW";
        public const string CompanyCreate = "COMPANY_CREATE";
        public const string CompanyUpdate = "COMPANY_UPDATE";
        public const string CompanyDelete = "COMPANY_DELETE";

        // Company Address
        public const string CompanyAddressView = "COMPANY_ADDRESS_VIEW";
        public const string CompanyAddressCreate = "COMPANY_ADDRESS_CREATE";
        public const string CompanyAddressUpdate = "COMPANY_ADDRESS_UPDATE";
        public const string CompanyAddressDelete = "COMPANY_ADDRESS_DELETE";

        // Item Category
        public const string ItemCategoryView = "ITEM_CATEGORY_VIEW";
        public const string ItemCategoryCreate = "ITEM_CATEGORY_CREATE";
        public const string ItemCategoryUpdate = "ITEM_CATEGORY_UPDATE";
        public const string ItemCategoryDelete = "ITEM_CATEGORY_DELETE";

        // Item
        public const string ItemView = "ITEM_VIEW";
        public const string ItemCreate = "ITEM_CREATE";
        public const string ItemUpdate = "ITEM_UPDATE";
        public const string ItemDelete = "ITEM_DELETE";

        // Product
        public const string ProductView = "PRODUCT_VIEW";
        public const string ProductCreate = "PRODUCT_CREATE";
        public const string ProductUpdate = "PRODUCT_UPDATE";
        public const string ProductDelete = "PRODUCT_DELETE";

        // Service
        public const string ServiceView = "SERVICE_VIEW";
        public const string ServiceCreate = "SERVICE_CREATE";
        public const string ServiceUpdate = "SERVICE_UPDATE";
        public const string ServiceDelete = "SERVICE_DELETE";

        // Pricing Parameter
        public const string PricingParameterView = "PRICING_PARAMETER_VIEW";
        public const string PricingParameterCreate = "PRICING_PARAMETER_CREATE";
        public const string PricingParameterUpdate = "PRICING_PARAMETER_UPDATE";
        public const string PricingParameterDelete = "PRICING_PARAMETER_DELETE";

        // Address Pricing Parameter
        public const string AddressPricingParameterView = "ADDRESS_PRICING_PARAMETER_VIEW";
        public const string AddressPricingParameterCreate = "ADDRESS_PRICING_PARAMETER_CREATE";
        public const string AddressPricingParameterUpdate = "ADDRESS_PRICING_PARAMETER_UPDATE";
        public const string AddressPricingParameterDelete = "ADDRESS_PRICING_PARAMETER_DELETE";

        // Transport
        public const string TransportView = "TRANSPORT_VIEW";
        public const string TransportCreate = "TRANSPORT_CREATE";
        public const string TransportUpdate = "TRANSPORT_UPDATE";
        public const string TransportDelete = "TRANSPORT_DELETE";
        public const string TransportManageStatus = "TRANSPORT_MANAGE_STATUS";
        public const string TransportCancel = "TRANSPORT_CANCEL";
        public const string TransportManageActualDates = "TRANSPORT_MANAGE_ACTUAL_DATES";
        public const string TransportManageDistances = "TRANSPORT_MANAGE_DISTANCES";

        // Transport Address
        public const string TransportAddressView = "TRANSPORT_ADDRESS_VIEW";
        public const string TransportAddressCreate = "TRANSPORT_ADDRESS_CREATE";
        public const string TransportAddressUpdate = "TRANSPORT_ADDRESS_UPDATE";
        public const string TransportAddressDelete = "TRANSPORT_ADDRESS_DELETE";

        // Transport Item
        public const string TransportItemView = "TRANSPORT_ITEM_VIEW";
        public const string TransportItemCreate = "TRANSPORT_ITEM_CREATE";
        public const string TransportItemUpdate = "TRANSPORT_ITEM_UPDATE";
        public const string TransportItemDelete = "TRANSPORT_ITEM_DELETE";

        // Transport Assignment
        public const string TransportAssignmentView = "TRANSPORT_ASSIGNMENT_VIEW";
        public const string TransportAssignmentCreate = "TRANSPORT_ASSIGNMENT_CREATE";
        public const string TransportAssignmentManageStatus = "TRANSPORT_ASSIGNMENT_MANAGE_STATUS";

        // Transport Cart Item
        public const string TransportCartItemView = "TRANSPORT_CART_ITEM_VIEW";
        public const string TransportCartItemCreate = "TRANSPORT_CART_ITEM_CREATE";
        public const string TransportCartItemUpdate = "TRANSPORT_CART_ITEM_UPDATE";
        public const string TransportCartItemDelete = "TRANSPORT_CART_ITEM_DELETE";

        // Price Calculation
        public const string PriceCalculationView = "PRICE_CALCULATION_VIEW";
        public const string PriceCalculationCalculate = "PRICE_CALCULATION_CALCULATE";

        // Transport Offer
        public const string TransportOfferView = "TRANSPORT_OFFER_VIEW";
        public const string TransportOfferCreate = "TRANSPORT_OFFER_CREATE";
        public const string TransportOfferSend = "TRANSPORT_OFFER_SEND";
        public const string TransportOfferApprove = "TRANSPORT_OFFER_APPROVE";
        public const string TransportOfferReject = "TRANSPORT_OFFER_REJECT";
        // Dashboard
        public const string DashboardView = "DASHBOARD_VIEW";
    }
}