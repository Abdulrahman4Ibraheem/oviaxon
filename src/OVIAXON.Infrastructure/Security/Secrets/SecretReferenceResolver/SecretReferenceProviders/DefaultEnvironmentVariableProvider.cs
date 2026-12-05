namespace OVIAXON.Infrastructure.Security.Secrets
{

    /// <summary>
    /// التنفيذ الافتراضي الذي يستخدم System.Environment.
    /// </summary>
    internal sealed class DefaultEnvironmentVariableProvider : IEnvironmentVariableProvider
    {
        public string? GetVariable(string variableName) 
            => Environment.GetEnvironmentVariable(variableName);
    }


}