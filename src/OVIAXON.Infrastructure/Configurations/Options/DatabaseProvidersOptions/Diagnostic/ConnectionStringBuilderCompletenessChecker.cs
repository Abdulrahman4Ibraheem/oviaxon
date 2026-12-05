
namespace OVIAXON.Infrastructure.Configurations.Options.Database
{

    /// <summary>
    /// يفحص الـ ConnectionStringBuilder الحقيقي المُثبَّت في Runtime عبر Reflection
    /// ويقارنه بالـ ModeledKeywords ليكشف ما لم يُغطَّ بعد.
    /// </summary>
    internal static class ConnectionStringBuilderCompletenessChecker
    {
        private static readonly HashSet<string> InfrastructureMembers = new(StringComparer.OrdinalIgnoreCase)
            {
                nameof(DbConnectionStringBuilder.ConnectionString),
                nameof(DbConnectionStringBuilder.Keys),
                nameof(DbConnectionStringBuilder.Values),
                nameof(DbConnectionStringBuilder.Count),
                nameof(DbConnectionStringBuilder.IsFixedSize),
                nameof(DbConnectionStringBuilder.IsReadOnly),
                "Item",
                "BrowsableConnectionString",

            };


        public static CompletenessReport Check(System.Type builderType, IEnumerable<string> modeledKeywords)
        {

            ArgumentNullException.ThrowIfNull(builderType);
            ArgumentNullException.ThrowIfNull(modeledKeywords);

            if (!typeof(DbConnectionStringBuilder).IsAssignableFrom(builderType))
            {
                throw new ArgumentException(
                    $"Type '{builderType.FullName}' must derive from '{nameof(DbConnectionStringBuilder)}'.",
                    nameof(builderType));
            }

            // 2. احترافية الـ Reflection: استعلام نظيف، سريع، وبدون Concat معقد
            var allProps = builderType
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.DeclaringType != typeof(DbConnectionStringBuilder) &&
                            p.DeclaringType != typeof(object))
                .Select(p => p.Name)
                .Where(name => !InfrastructureMembers.Contains(name))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToList(); // ToList هنا فقط للتجهيز الداخلي

            var modeled = new HashSet<string>(modeledKeywords, StringComparer.OrdinalIgnoreCase);

            var unmapped = allProps
                .Where(p => !modeled.Contains(p))
                .ToList();

            // 3. تغليف النتائج بـ AsReadOnly لمنع التلاعب بها (Casting Hack Prevention)
            return new CompletenessReport(
                BuilderType: builderType,
                AllBuilderProperties: allProps.AsReadOnly(),
                ModeledProperties: modeled.ToList().AsReadOnly(),
                UnmappedProperties: unmapped.AsReadOnly()
            );

        }

    }

}