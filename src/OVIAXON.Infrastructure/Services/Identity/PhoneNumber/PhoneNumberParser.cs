
namespace OVIAXON.Infrastructure.Services.Identity
{
    internal static class PhoneNumberParser
    {

        private static readonly PhoneNumberUtil Util = PhoneNumberUtil.GetInstance();

        public static PhoneAnalysisResult Analyze(string input, string? defaultRegion = null)
        {

            try
            {

                var number = Util.Parse(input, defaultRegion);

                if (!Util.IsValidNumber(number))
                {
                    return new(
                        false,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        "Invalid phone");
                }


                var phoneNumberE164 = Util.Format(number, PhoneNumberFormat.E164);

                var internationalFormat = Util.Format(number, PhoneNumberFormat.INTERNATIONAL);

                var nationalFormat = Util.Format(number, PhoneNumberFormat.NATIONAL);

                var rfc3966Format = Util.Format(number, PhoneNumberFormat.RFC3966);

                var countryCode = number.CountryCode.ToString();

                var regionCode = Util.GetRegionCodeForNumber(number);

                var type = Util.GetNumberType(number);

                PhoneNumberToCarrierMapper carrierMapper = PhoneNumberToCarrierMapper.GetInstance();

                string carrierName = carrierMapper.GetNameForNumber(number, Locale.English);

                return new PhoneAnalysisResult
                (
                    true,
                    phoneNumberE164,
                    internationalFormat,
                    nationalFormat,
                    rfc3966Format,
                    countryCode,
                    regionCode,
                    CountryCodes.IsoAlpha2ToCountryName[regionCode],
                    number.NationalNumber,
                    type,
                    type == PhoneNumberType.MOBILE,
                    type == PhoneNumberType.FIXED_LINE,
                    type == PhoneNumberType.VOIP,
                    PhoneNumberToTimeZonesMapper.GetInstance()
                        .GetTimeZonesForNumber(number).ToArray(),
                    carrierName,
                    null
                );

            }
            catch (Exception ex)
            {
                return new(
                    false,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    ex.Message);

            }

        }

    }

}
