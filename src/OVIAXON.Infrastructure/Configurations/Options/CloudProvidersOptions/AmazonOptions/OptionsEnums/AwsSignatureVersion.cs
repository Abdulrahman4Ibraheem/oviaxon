using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    public enum AwsSignatureVersion 
    { 
        V4,
        V4a, 
        S3V4, 
        S3V4a
    }
}