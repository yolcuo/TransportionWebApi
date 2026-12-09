using System.Security.Cryptography;
using System.Text.Json;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.BL.Helpers
{
    public static class PriceCalculationHashHelper
    {
        public static string Generate(
            Transport transport,
            TransportAssignment assignment,
            CompanyAddress companyAddress,
            TransportAddress pickupAddress,
            TransportAddress deliveryAddress,
            IEnumerable<TransportItem> items,
            IEnumerable<TransportCartItem> cartItems)
        {
            var snapshot = new
            {
                Version = 1,

                Transport = new
                {
                    transport.Id,
                    transport.CustomerId,
                    transport.TransportType,
                    transport.TransportScope,

                    TargetPickupDate =
                        transport.TargetPickupDate?.Ticks,

                    TargetDeliveryDate =
                        transport.TargetDeliveryDate?.Ticks,

                    transport.CompanyPickupDistanceKm,
                    transport.PickupDeliveryDistanceKm
                },

                Assignment = new
                {
                    assignment.Id,
                    assignment.CompanyId,
                    assignment.CompanyAddressId
                },

                CompanyAddress = new
                {
                    companyAddress.Id,
                    companyAddress.CountryId,
                    companyAddress.CityId,
                    companyAddress.PostalCodeId,
                    companyAddress.Street,
                    companyAddress.HouseNumber,
                    companyAddress.Latitude,
                    companyAddress.Longitude
                },

                PickupAddress = MapAddress(pickupAddress),

                DeliveryAddress = MapAddress(deliveryAddress),

                Items = items
                    .OrderBy(x => x.Id)
                    .Select(x => new
                    {
                        x.Id,
                        x.ItemId,
                        x.Name,
                        x.Quantity,

                        x.Width,
                        x.Height,
                        x.Depth,
                        x.Volume,
                        x.Weight,

                        x.UnitPrice,
                        x.CalculatedAmount,

                        x.RequiresAssembly,
                        x.RequiresDisassembly,

                        x.AssemblyAmount,
                        x.DisassemblyAmount
                    })
                    .ToList(),

                CartItems = cartItems
                    .Where(x =>
                        x.ItemType != CartItemType.Transport)
                    .OrderBy(x => x.Id)
                    .Select(x => new
                    {
                        x.Id,
                        x.ItemType,
                        x.ProductId,
                        x.ServiceId,
                        x.TransactionType,
                        x.Name,
                        x.Description,
                        x.Quantity,
                        x.UnitPrice,
                        x.TotalAmount,

                        RentalStartDate =
                            x.RentalStartDate?.Ticks,

                        RentalEndDate =
                            x.RentalEndDate?.Ticks,

                        x.RentalPriceType,
                        x.ServicePricingType
                    })
                    .ToList()
            };

            var bytes =
                JsonSerializer.SerializeToUtf8Bytes(snapshot);

            var hash = SHA256.HashData(bytes);

            return Convert.ToHexString(hash);
        }

        private static object MapAddress(
            TransportAddress address)
        {
            return new
            {
                address.Id,
                address.AddressRole,
                address.AddressType,

                address.CountryId,
                address.CityId,
                address.PostalCodeId,

                address.Street,
                address.HouseNumber,
                address.AddressDetail,

                address.FloorNumber,
                address.HasElevator,
                address.IsElevatorSuitable,
                address.RequiresExternalLift,
                address.HasParkingArea,
                address.WalkingDistance,
                address.RequiresParkingPermit,
                address.RequiresStreetClosure,
                address.StreetClosurePermitBy,

                address.Latitude,
                address.Longitude
            };
        }
    }
}