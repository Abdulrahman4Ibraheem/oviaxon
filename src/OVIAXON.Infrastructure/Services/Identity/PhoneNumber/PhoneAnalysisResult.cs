
namespace OVIAXON.Infrastructure.Services.Identity
{
    internal sealed record PhoneAnalysisResult
        (
        bool Success,
        string? E164Format,
        string? InternationalFormat,
        string? NationalFormat,
        string? RFC3966Format,
        string? CountryCallingCode,
        string? RegionCode,
        string? CountryName,
        ulong? NationalNumber,
        PhoneNumberType? NumberType,
        bool? IsMobile,
        bool? IsFixedLine,
        bool? IsVoip,
        string[]? TimeZones,
        string? Carrier,
        string? Error
        );
}
