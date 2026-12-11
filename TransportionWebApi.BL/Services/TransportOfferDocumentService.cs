using Microsoft.Extensions.Options;
using System.Text.Json;
using TransportionWebApi.BL.Helpers;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.BL.Models;
using TransportionWebApi.BL.Options;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.DTOs.TransportOfferDocument;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.BL.Services
{
    public class TransportOfferDocumentService
        : ITransportOfferDocumentService
    {
        private readonly IGenericRepository<TransportOfferDocument>
            _document;

        private readonly IGenericRepository<Transport>
            _transport;

        private readonly IGenericRepository<Customer>
            _customer;

        private readonly IGenericRepository<TransportAddress>
            _transportAddress;

        private readonly IGenericRepository<TransportItem>
            _transportItem;

        private readonly IGenericRepository<TransportCartItem>
            _transportCartItem;

        private readonly IGenericRepository<PriceCalculation>
            _priceCalculation;

        private readonly IGenericRepository<Company>
            _company;

        private readonly IGenericRepository<Country>
            _country;

        private readonly IGenericRepository<City>
            _city;

        private readonly IGenericRepository<PostalCode>
            _postalCode;

        private readonly IGenericRepository<TransportAssignment>
            _transportAssignment;

        private readonly IPdfService _pdfService;

        private readonly OfferPdfOptions _options;
        private readonly IGenericRepository<CompanyAddress> _companyAddress;

        public TransportOfferDocumentService(
            IGenericRepository<TransportOfferDocument> document,
            IGenericRepository<Transport> transport,
            IGenericRepository<Customer> customer,
            IGenericRepository<TransportAddress> transportAddress,
            IGenericRepository<TransportItem> transportItem,
            IGenericRepository<TransportCartItem> transportCartItem,
            IGenericRepository<PriceCalculation> priceCalculation,
            IGenericRepository<Company> company,
            IGenericRepository<Country> country,
            IGenericRepository<City> city,
            IGenericRepository<PostalCode> postalCode,
            IGenericRepository<TransportAssignment> transportAssignment,
            IPdfService pdfService,
            IOptions<OfferPdfOptions> options,
            IGenericRepository<CompanyAddress> companyAddress)
        {
            _document = document;
            _transport = transport;
            _customer = customer;
            _transportAddress = transportAddress;
            _transportItem = transportItem;
            _transportCartItem = transportCartItem;
            _priceCalculation = priceCalculation;
            _company = company;
            _country = country;
            _city = city;
            _postalCode = postalCode;
            _transportAssignment = transportAssignment;
            _pdfService = pdfService;
            _options = options.Value;
            _companyAddress = companyAddress;
        }

        #region Create

        public async Task<TransportOfferDocument> CreateAsync(
            TransportOfferHistory offer,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(offer);

            cancellationToken.ThrowIfCancellationRequested();

            if (offer.Id == Guid.Empty)
            {
                throw new ValidationException(
                    "Offer ID is required.");
            }

            if (await _document.AnyAsync(x =>
                x.TransportOfferHistoryId == offer.Id))
            {
                throw new ConflictException(
                    "A document already exists for this offer.");
            }

            var snapshot = await BuildSnapshotAsync(offer);

            cancellationToken.ThrowIfCancellationRequested();

            var pdfContent =
                _pdfService.GenerateOfferPdf(snapshot);

            if (pdfContent.Length == 0)
            {
                throw new BusinessException(
                    "Offer PDF could not be generated.");
            }

            var document = new TransportOfferDocument
            {
                Id = Guid.NewGuid(),

                TransportOfferHistoryId = offer.Id,

                TransportOfferHistory = offer,

                FileName = $"Angebot-{offer.Id:N}.pdf",

                PdfContent = pdfContent,

                SnapshotJson = JsonSerializer.Serialize(snapshot),

                SnapshotVersion = snapshot.Version,

                LanguageCode = snapshot.LanguageCode,

                CreatedBy = offer.CreatedBy,

                CreatedDate = DateTime.UtcNow
            };

            cancellationToken.ThrowIfCancellationRequested();

            await _document.AddAsync(document);

            return document;
        }

        #endregion

        #region Get

        public async Task<TransportOfferDocumentDto?>
            GetByOfferIdAsync(
                Guid offerId,
                CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var entity = await _document.GetAsync(x =>
                x.TransportOfferHistoryId == offerId);

            if (entity == null)
                return null;

            return Map(entity);
        }

        public async Task<OfferPdfFile?> GetPdfAsync(
            Guid offerId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var entity = await _document.GetAsync(x =>
                x.TransportOfferHistoryId == offerId);

            if (entity == null)
                return null;

            return new OfferPdfFile
            {
                FileName = entity.FileName,

                ContentType = "application/pdf",

                Content = entity.PdfContent
            };
        }

        #endregion

        #region Build Snapshot

        private async Task<OfferSnapshot> BuildSnapshotAsync(
            TransportOfferHistory offer)
        {
            var transport =
                await _transport.GetByIdAsync(
                    offer.TransportId)
                ?? throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.Transport);

            var customer =
                await _customer.GetByIdAsync(
                    transport.CustomerId)
                ?? throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.Customer);

            var calculation =
                await _priceCalculation.GetByIdAsync(
                    offer.PriceCalculationId)
                ?? throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.PriceCalculation);

            if (calculation.TransportId != transport.Id)
            {
                throw new ConflictException(
                    "Invalid price calculation.");
            }

            if (!calculation.IsCurrent ||
                calculation.TotalAmount != offer.CalculatedAmount ||
                calculation.TotalAmount != transport.CalculatedAmount)
            {
                throw new ConflictException(
                    "Please recalculate the transport price.");
            }

            var assignment = await _transportAssignment
                .GetAsync(x =>
                    x.TransportId == transport.Id &&
                    x.IsCurrent)
                ?? throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.TransportAssignment);

            if (assignment.CompanyId != calculation.CompanyId ||
                assignment.CompanyAddressId !=
                    calculation.CompanyAddressId)
            {
                throw new ConflictException(
                    "Transport assignment has changed. " +
                    "Please recalculate the price.");
            }

            var company = await _company.GetByIdAsync(
                calculation.CompanyId)
                ?? throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.Company);

            var pickup = await _transportAddress.GetAsync(x =>
                x.TransportId == transport.Id &&
                x.AddressRole == AddressRole.Pickup)
                ?? throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.TransportAddress);

            var delivery = await _transportAddress.GetAsync(x =>
                x.TransportId == transport.Id &&
                x.AddressRole == AddressRole.Delivery)
                ?? throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.TransportAddress);

            var items = await _transportItem.GetAllAsync(x =>
                x.TransportId == transport.Id);

            var cartItems = await _transportCartItem.GetAllAsync(x =>
                x.TransportId == transport.Id);
            var companyAddress =
    await _companyAddress.GetByIdAsync(
        calculation.CompanyAddressId)
    ?? throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.CompanyAddress);

            var currentHash =
                PriceCalculationHashHelper.Generate(
                    transport,
                    assignment,
                    companyAddress,
                    pickup,
                    delivery,
                    items,
                    cartItems);

            if (string.IsNullOrWhiteSpace(
                    calculation.InputSnapshotHash) ||
                !string.Equals(
                    calculation.InputSnapshotHash,
                    currentHash,
                    StringComparison.Ordinal))
            {
                throw new ConflictException(
                    "Transport pricing inputs have changed. " +
                    "Please recalculate the price before creating an offer.");
            }

            // The main transport price is already included
            // in the total offer amount.

            cartItems = cartItems
                .Where(x => x.ItemType != CartItemType.Transport)
                .ToList();

            var customerName =
                $"{customer.FirstName} {customer.LastName}".Trim();

            if (string.IsNullOrWhiteSpace(customerName))
            {
                customerName =
                    customer.CompanyName ?? string.Empty;
            }

            return new OfferSnapshot
            {
                Version = 1,

                OfferId = offer.Id,

                TransportId = transport.Id,

                TransportNumber = transport.TransportNumber,

                PriceCalculationId = calculation.Id,

                OfferDate = offer.CreatedDate,

                LanguageCode = _options.LanguageCode,

                // Offer issuer

                IssuerName = _options.IssuerName,

                IssuerAddress = _options.IssuerAddress,

                IssuerPhone = _options.IssuerPhone,

                IssuerEmail = _options.IssuerEmail,

                IssuerWebsite = _options.IssuerWebsite,

                // Customer

                CustomerName = customerName,

                CustomerCompanyName = customer.CompanyName,

                CustomerEmail =
                    !string.IsNullOrWhiteSpace(customer.Mail1)
                        ? customer.Mail1
                        : customer.Mail2,

                CustomerPhone =
                    !string.IsNullOrWhiteSpace(customer.Telephone1)
                        ? FormatPhone(
                            customer.DialCode1,
                            customer.Telephone1)
                        : FormatPhone(
                            customer.DialCode2,
                            customer.Telephone2),

                // Transport

                TransportType =
                    transport.TransportType.ToString(),

                TransportScope =
                    transport.TransportScope.ToString(),

                TargetPickupDate =
                    transport.TargetPickupDate,

                TargetDeliveryDate =
                    transport.TargetDeliveryDate,

                // Assigned company

                CompanyName = company.Name,

                // Distance

                CompanyPickupDistanceKm =
                    calculation.CompanyPickupDistanceKm,

                PickupDeliveryDistanceKm =
                    calculation.PickupDeliveryDistanceKm,

                TotalDistanceKm =
                    calculation.TotalDistanceKm,

                // Addresses

                PickupAddress =
                    await BuildAddressSnapshotAsync(pickup),

                DeliveryAddress =
                    await BuildAddressSnapshotAsync(delivery),

                // Transport Items

                Items = items
                    .OrderBy(x => x.CreatedDate)
                    .ThenBy(x => x.Id)
                    .Select(x => new OfferItemSnapshot
                    {
                        Name = x.Name,
                        Quantity = x.Quantity,

                        Width = x.Width,
                        Height = x.Height,
                        Depth = x.Depth,

                        Volume = x.Volume,
                        Weight = x.Weight,

                        RequiresAssembly = x.RequiresAssembly,

                        RequiresDisassembly =
                            x.RequiresDisassembly
                    })
                    .ToList(),

                // Cart Items

                CartItems = cartItems
                    .OrderBy(x => x.CreatedDate)
                    .ThenBy(x => x.Id)
                    .Select(x => new OfferCartItemSnapshot
                    {
                        Name = x.Name,

                        ItemType = x.ItemType.ToString(),

                        Description = x.Description,

                        Quantity = x.Quantity,

                        UnitPrice = x.UnitPrice,

                        TotalAmount = x.TotalAmount,

                        TransactionType =
                            x.TransactionType?.ToString(),

                        RentalPriceType =
                            x.RentalPriceType?.ToString(),

                        RentalStartDate = x.RentalStartDate,

                        RentalEndDate = x.RentalEndDate
                    })
                    .ToList(),

                // Price Calculation

                BaseAmount = calculation.BaseAmount,

                DistanceAmount = calculation.DistanceAmount,

                PickupAddressAmount =
                    calculation.PickupAddressAmount,

                DeliveryAddressAmount =
                    calculation.DeliveryAddressAmount,

                TransportItemsAmount =
                    calculation.TransportItemsAmount,

                AssemblyAmount = calculation.AssemblyAmount,

                DisassemblyAmount =
                    calculation.DisassemblyAmount,

                ProductsAmount = calculation.ProductsAmount,

                ServicesAmount = calculation.ServicesAmount,

                AdditionalFeesAmount =
                    calculation.AdditionalFeesAmount,

                CalculatedAmount = offer.CalculatedAmount,

                OfferedAmount = offer.OfferedAmount,

                Currency = "EUR",

                IsVatIncluded = true
            };
        }

        #endregion

        #region Address Snapshot

        private async Task<OfferAddressSnapshot>
            BuildAddressSnapshotAsync(TransportAddress address)
        {
            var country = await _country.GetByIdAsync(
                address.CountryId)
                ?? throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.Country);

            var city = await _city.GetByIdAsync(
                address.CityId)
                ?? throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.City);

            var postalCode = await _postalCode.GetByIdAsync(
                address.PostalCodeId)
                ?? throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.PostalCode);

            return new OfferAddressSnapshot
            {
                AddressRole = address.AddressRole.ToString(),

                AddressType = address.AddressType.ToString(),

                Country = country.CountryName,

                City = city.CityName,

                PostalCode = postalCode.Code,

                Street = address.Street,

                HouseNumber = address.HouseNumber,

                AddressDetail = address.AddressDetail,

                FloorNumber = address.FloorNumber,

                HasElevator = address.HasElevator,

                IsElevatorSuitable =
                    address.IsElevatorSuitable,

                RequiresExternalLift =
                    address.RequiresExternalLift,

                HasParkingArea = address.HasParkingArea,

                WalkingDistance = address.WalkingDistance,

                RequiresParkingPermit =
                    address.RequiresParkingPermit,

                RequiresStreetClosure =
                    address.RequiresStreetClosure,

                StreetClosurePermitBy =
                    address.StreetClosurePermitBy?.ToString()
            };
        }

        #endregion

        #region Mapping

        private static TransportOfferDocumentDto Map(
            TransportOfferDocument entity)
        {
            return new TransportOfferDocumentDto
            {
                Id = entity.Id,

                TransportOfferHistoryId =
                    entity.TransportOfferHistoryId,

                FileName = entity.FileName,

                LanguageCode = entity.LanguageCode,

                SnapshotVersion = entity.SnapshotVersion,

                FileSize = entity.PdfContent.LongLength,

                ContentType = "application/pdf",

                CreatedDate = entity.CreatedDate,

                CreatedBy = entity.CreatedBy,

                UpdatedDate = entity.UpdatedDate,

                UpdatedBy = entity.UpdatedBy
            };
        }

        #endregion

        #region Helpers

        private static string? FormatPhone(
            string? dialCode,
            string? telephone)
        {
            if (string.IsNullOrWhiteSpace(telephone))
                return null;

            return $"{dialCode} {telephone}".Trim();
        }

        #endregion
    }
}