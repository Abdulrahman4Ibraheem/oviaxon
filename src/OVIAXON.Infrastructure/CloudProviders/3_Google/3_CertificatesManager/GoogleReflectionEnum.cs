
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal static class GoogleReflectionEnum
    {
        public static void Set<T>(T target, string propertyName, string value)
        {
            System.Reflection.PropertyInfo? property = typeof(T).GetProperty(propertyName);
            if (property is null || !property.PropertyType.IsEnum)
                throw new InvalidOperationException($"{typeof(T).Name}.{propertyName} is not an enum property.");
            property.SetValue(target, System.Enum.Parse(property.PropertyType, value, true));
        }
    }


}
