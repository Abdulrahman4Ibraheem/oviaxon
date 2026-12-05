using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{
    public sealed record GoogleValidationReport(
        IReadOnlyList<GoogleValidationError> Errors,
        IReadOnlyList<GoogleValidationError> Warnings)
    {
        public bool IsValid => Errors.Count == 0;
    }
}
