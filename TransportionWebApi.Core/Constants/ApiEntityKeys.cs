namespace TransportionWebApi.Core.Constants
{
    public static class ApiEntityKeys
    {
        // Personnel & Authorization
        public const string Personnel = "Entity.Personnel";
        public const string Role = "Entity.Role";
        public const string Permission = "Entity.Permission";

        // Location
        public const string Country = "Entity.Country";
        public const string City = "Entity.City";
        public const string PostalCode = "Entity.PostalCode";

        // Customer
        public const string Customer = "Entity.Customer";
        public const string CustomerAddress = "Entity.CustomerAddress";

        // Company
        public const string Company = "Entity.Company";
        public const string CompanyAddress = "Entity.CompanyAddress";

        // Catalog
        public const string ItemCategory = "Entity.ItemCategory";
        public const string Item = "Entity.Item";
        public const string Product = "Entity.Product";
        public const string Service = "Entity.Service";

        // Pricing
        public const string PricingParameter = "Entity.PricingParameter";
        public const string AddressPricingParameter = "Entity.AddressPricingParameter";
        public const string PriceCalculation = "Entity.PriceCalculation";

        // Transport
        public const string Transport = "Entity.Transport";
        public const string TransportAddress = "Entity.TransportAddress";
        public const string TransportItem = "Entity.TransportItem";
        public const string TransportAssignment = "Entity.TransportAssignment";
        public const string TransportCartItem = "Entity.TransportCartItem";

        // Offer
        public const string TransportOffer = "Entity.TransportOffer";
        public const string TransportOfferDocument = "Entity.TransportOfferDocument";
        public const string TransportOfferEmail = "Entity.TransportOfferEmail";
    }
}