
namespace OVIAXON.Infrastructure.Services.Identity
{

    public enum EmailNormalizationMode
    {
        // Keep local-part as user typed; lower-case domain only
        DomainLowercaseOnly = 0,

        // Lower-case both local-part and domain; use only if your policy explicitly says so
        FullLowercase = 1,

        // Do only trim; no case changes
        StrictTrimOnly = 2
    }

}
