using System.Globalization;
using Microsoft.AspNetCore.Localization;
using TransportionWebApi.Core.Constants;

namespace TransportionWebApi.API.Extensions
{
    public static class LocalizationExtensions
    {
        public static IServiceCollection AddApplicationLocalization(
            this IServiceCollection services)
        {
            services.AddLocalization(options =>
            {
                options.ResourcesPath = "Resources";
            });

            services.Configure<RequestLocalizationOptions>(
                options =>
                {
                    var supportedCultures = SupportedLanguages.All
                        .Select(x => CultureInfo.GetCultureInfo(x))
                        .ToList();

                    var formattingCulture =
                        CultureInfo.GetCultureInfo(
                            SupportedLanguages.English);

                    options.DefaultRequestCulture =
                        new RequestCulture(
                            formattingCulture,
                            CultureInfo.GetCultureInfo(
                                SupportedLanguages.Default));

                    options.SupportedCultures =
                        new List<CultureInfo>
                        {
                            formattingCulture
                        };

                    options.SupportedUICultures =
                        supportedCultures;

                    options.ApplyCurrentCultureToResponseHeaders = true;

                    options.RequestCultureProviders.Clear();

                    options.RequestCultureProviders.Add(
                        new CustomRequestCultureProvider(context =>
                        {
                            var languages = context.Request
                                .GetTypedHeaders()
                                .AcceptLanguage
                                .Where(x => (x.Quality ?? 1) > 0)
                                .OrderByDescending(
                                    x => x.Quality ?? 1);

                            foreach (var item in languages)
                            {
                                var value = item.Value.ToString();

                                var language = ResolveLanguage(value);

                                if (language != null)
                                {
                                    return Task.FromResult<
                                        ProviderCultureResult?>(
                                            new ProviderCultureResult(
                                                SupportedLanguages.English,
                                                language));
                                }
                            }

                            return Task.FromResult<
                                ProviderCultureResult?>(null);
                        }));
                });

            return services;
        }

        private static string? ResolveLanguage(string value)
        {
            var normalized =
                SupportedLanguages.Normalize(value);

            if (normalized != null)
                return normalized;

            var language = value
                .Split('-')[0]
                .ToLowerInvariant();

            return language switch
            {
                "de" => SupportedLanguages.German,
                "en" => SupportedLanguages.English,
                "tr" => SupportedLanguages.Turkish,
                _ => null
            };
        }
    }
}