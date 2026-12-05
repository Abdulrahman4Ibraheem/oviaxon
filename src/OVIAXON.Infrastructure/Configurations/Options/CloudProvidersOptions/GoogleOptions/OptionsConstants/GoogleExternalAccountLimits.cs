using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    // 2. الحدود التي تفرضها Google - تستخدم في الـ Validation
    internal static class GoogleExternalAccountLimits
    {
        public const int MinExecutableTimeoutMs = 5_000;
        public const int MaxExecutableTimeoutMs = 120_000;
        public const int MinImpersonationLifetimeSeconds = 600;
        public const int MaxImpersonationLifetimeSeconds = 43_200;
    }

}
