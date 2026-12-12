using TransportionWebApi.Core.Constants;
using System.Globalization;
using System.Text.Json;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.BL.Options;
using TransportionWebApi.Core.Exceptions;

namespace TransportionWebApi.BL.Services
{
    public class OsrmDistanceService : IDistanceService
    {
        private readonly HttpClient _httpClient;
        private readonly OsrmOptions _options;

        public OsrmDistanceService(
            HttpClient httpClient,
            OsrmOptions options)
        {
            _httpClient = httpClient;
            _options = options;
        }

        public async Task<decimal> GetDistanceKmAsync(
            decimal originLatitude,
            decimal originLongitude,
            decimal destinationLatitude,
            decimal destinationLongitude)
        {
            ValidateCoordinates(
                originLatitude,
                originLongitude);

            ValidateCoordinates(
                destinationLatitude,
                destinationLongitude);

            if (originLatitude == destinationLatitude &&
                originLongitude == destinationLongitude)
            {
                return 0m;
            }

            var culture = CultureInfo.InvariantCulture;

            var origin =
                $"{originLongitude.ToString(culture)}," +
                $"{originLatitude.ToString(culture)}";

            var destination =
                $"{destinationLongitude.ToString(culture)}," +
                $"{destinationLatitude.ToString(culture)}";

            var url =
                $"route/v1/{_options.Profile}/" +
                $"{origin};{destination}" +
                "?overview=false&alternatives=false&steps=false";

            using var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"OSRM request failed. " +
                    $"Status code: {(int)response.StatusCode}");
            }

            var content =
                await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(content);

            var root = document.RootElement;

            if (!root.TryGetProperty("code", out var code) ||
                code.GetString() != "Ok")
            {
                throw new BusinessException(
                    ApiMessageKeys.RoadRouteNotCalculated);
            }

            if (!root.TryGetProperty("routes", out var routes) ||
                routes.ValueKind != JsonValueKind.Array ||
                routes.GetArrayLength() == 0)
            {
                throw new BusinessException(
                    ApiMessageKeys.OsrmRouteMissing);
            }

            if (!routes[0].TryGetProperty(
                    "distance", out var distanceElement) ||
                !distanceElement.TryGetDecimal(
                    out var distanceMeters) ||
                distanceMeters < 0)
            {
                throw new InvalidOperationException(
                    "OSRM returned an invalid distance.");
            }

            return Math.Round(
                distanceMeters / 1000m,
                4,
                MidpointRounding.AwayFromZero);
        }

        private static void ValidateCoordinates(
            decimal latitude,
            decimal longitude)
        {
            if (latitude < -90 || latitude > 90)
            {
                throw new ValidationException(
                    ApiMessageKeys.LatitudeOutOfRange);
            }

            if (longitude < -180 || longitude > 180)
            {
                throw new ValidationException(
                    ApiMessageKeys.LongitudeOutOfRange);
            }
        }
    }
}