namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{
    internal sealed class GoogleOptionsValidationException : Microsoft.Extensions.Options.OptionsValidationException
    {
        public GoogleOptionsValidationException(string optionsName, System.Type optionsType, IEnumerable<string> failureMessages)
            : base(optionsName, optionsType, failureMessages)
        {

        }

    }

}