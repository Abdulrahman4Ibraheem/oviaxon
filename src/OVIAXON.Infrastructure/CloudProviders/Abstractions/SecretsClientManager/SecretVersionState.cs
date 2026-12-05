using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    public enum SecretVersionState
    {
        Unknown = 0,
        Active,
        Enabled,
        Disabled,
        ScheduledForDestruction,
        Destroyed

    }
}
