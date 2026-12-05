namespace OVIAXON.Infrastructure.Security.Secrets
{

    /// <summary>
    /// تجريد (Abstraction) للوصول لمتغيرات البيئة لضمان قابلية الاختبار بنسبة 100%.
    /// </summary>
    internal interface IEnvironmentVariableProvider
    {
        string? GetVariable(string variableName);
    }


}