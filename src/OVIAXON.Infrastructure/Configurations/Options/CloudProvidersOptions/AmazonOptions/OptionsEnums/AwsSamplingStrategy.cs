using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    public enum AwsSamplingStrategy 
    { 
        AlwaysOn,
        AlwaysOff,
        TraceIdRatio, 
        ParentBased 
    }
}