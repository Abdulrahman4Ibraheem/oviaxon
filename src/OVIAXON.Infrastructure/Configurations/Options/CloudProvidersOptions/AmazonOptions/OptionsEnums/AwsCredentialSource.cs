using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{
    
    // ==============================================================================================
    // Region: Enums
    // ==============================================================================================

    public enum AwsCredentialSource
    {
        DefaultChain = 0,
        WebIdentityEnvironment = 1,
        WebIdentityTokenFile = 2,
        AccessKey = 3,
        AssumeRole = 4,
        SharedProfile = 5,
        InstanceProfile = 6,
        SsoProfile = 7,
        Process = 8
    }
}