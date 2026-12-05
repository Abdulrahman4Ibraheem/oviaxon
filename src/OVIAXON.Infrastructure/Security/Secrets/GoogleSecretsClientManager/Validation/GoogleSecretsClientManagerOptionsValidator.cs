using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal sealed class GoogleSecretsClientManagerOptionsValidator : IValidateOptions<GoogleSecretsClientManagerOptions>
    {
        public ValidateOptionsResult Validate(string? name, GoogleSecretsClientManagerOptions options) =>
            options.TryValidate(out var error) ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(error);
    }

}
