namespace TransportionWebApi.Core.Constants
{
    public static class SupportedLanguages
    {
        public const string German = "de-DE";

        public const string English = "en-GB";

        public const string Turkish = "tr-TR";

        public const string Default = German;

        public static IReadOnlyList<string> All { get; } =
            Array.AsReadOnly(new[]
            {
                German,
                English,
                Turkish
            });

        public static bool IsSupported(string? language)
        {
            return Normalize(language) != null;
        }

        public static string? Normalize(string? language)
        {
            if (string.IsNullOrWhiteSpace(language))
                return null;

            return All.FirstOrDefault(x =>
                string.Equals(
                    x,
                    language.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }
    }
}