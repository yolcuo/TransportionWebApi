using System.Globalization;
using System.Text.RegularExpressions;
using PhoneNumbers;

namespace TransportionWebApi.BL.Helpers
{
    public static class PhoneNumberHelper
    {
        private static readonly PhoneNumberUtil PhoneUtil =
            PhoneNumberUtil.GetInstance();

        public static string? NormalizeToE164(
            string? dialCode,
            string? telephone)
        {
            if (string.IsNullOrWhiteSpace(dialCode) ||
                string.IsNullOrWhiteSpace(telephone))
            {
                return null;
            }

            var code = Regex.Match(
                dialCode.Trim(),
                @"\A(?:\+|00)?([1-9][0-9]{0,2})\z");

            if (!code.Success)
                return null;

            var countryCode = int.Parse(
                code.Groups[1].Value,
                CultureInfo.InvariantCulture);

            var number = Regex.Replace(
                telephone.Trim(),
                @"[ \t().-]",
                string.Empty);

            if (!Regex.IsMatch(number, @"\A\+?[0-9]+\z"))
                return null;

            var candidate = number.StartsWith("+")
                ? number
                : number.StartsWith("00")
                    ? "+" + number[2..]
                    : "+" + code.Groups[1].Value + number;

            try
            {
                var parsedNumber = PhoneUtil.Parse(
                    candidate,
                    "ZZ");

                if (parsedNumber.CountryCode != countryCode)
                    return null;

                if (!PhoneUtil.IsValidNumber(parsedNumber))
                    return null;

                var formatted = PhoneUtil.Format(
                    parsedNumber,
                    PhoneNumberFormat.E164);

                return Regex.IsMatch(
                    formatted,
                    @"\A\+[1-9][0-9]{1,14}\z")
                        ? formatted
                        : null;
            }
            catch (NumberParseException)
            {
                return null;
            }
        }

        public static string? CreateCallUri(
            string? dialCode,
            string? telephone)
        {
            var number = NormalizeToE164(
                dialCode,
                telephone);

            return number == null
                ? null
                : $"tel:{number}";
        }
    }
}