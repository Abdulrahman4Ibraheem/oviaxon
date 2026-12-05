namespace OVIAXON.Infrastructure.Security.Secrets
{
    public readonly record struct SecretReference
    {
        public string Scheme { get; init; }
        public string Resource { get; init; }
        public IReadOnlyDictionary<string, string> Parameters { get; init; }

        public SecretReference(
            string scheme,
            string resource,
            IReadOnlyDictionary<string, string> parameters)
        {
            // 1. التحقق الدفاعي (Defensive Validation)
            if (string.IsNullOrWhiteSpace(scheme))
                throw new ArgumentException("Scheme cannot be null or empty.", nameof(scheme));

            if (string.IsNullOrWhiteSpace(resource))
                throw new ArgumentException("Resource cannot be null or empty.", nameof(resource));

            Scheme = scheme.Trim();
            Resource = resource.Trim();

            // نمنع القاموس من أن يكون null لضمان عدم انهيار الـ Indexer
            Parameters = parameters ?? new Dictionary<string, string>();
        }

        // 2. Indexer آمن وسريع
        public string? this[string key]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(key))
                    return null;

                // محاولة القراءة مع تجاهل حالة الأحرف لتسهيل الاستخدام
                if (Parameters.TryGetValue(key, out var value))
                    return value;

                // إذا لم يجدها، نبحث يدوياً (حل بديل إذا لم يكن القاموس يدعم تجاهل الحالة)
                foreach (var kvp in Parameters)
                {
                    if (string.Equals(kvp.Key, key, StringComparison.OrdinalIgnoreCase))
                        return kvp.Value;
                }

                return null;

            }

        }

        // 3. استخدام ToString آمن للـ Logging (لا يكشف الـ Parameters أبداً)
        public override string ToString() => $"{Scheme}://{Resource}";

        // 4. المساواة القيمية الحقيقية (Value Equality) للقاموس
        // هذا ضروري لكي تعمل المقارنات و HashSets بشكل صحيح
        public bool Equals(SecretReference other)
        {
            if (!string.Equals(Scheme, other.Scheme, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(Resource, other.Resource, StringComparison.Ordinal))
                return false;

            if (Parameters.Count != other.Parameters.Count)
                return false;

            foreach (var kvp in Parameters)
            {
                if (!other.Parameters.TryGetValue(kvp.Key, out var otherValue) ||
                    !string.Equals(kvp.Value, otherValue, StringComparison.Ordinal))
                    return false;
            }

            return true;
        }

        public override int GetHashCode()
        {
            // استخدام HashCode.Combine لتوليد هاش سريع وآمن
            var hash = new HashCode();
            hash.Add(Scheme, StringComparer.OrdinalIgnoreCase);
            hash.Add(Resource, StringComparer.Ordinal);

            // إضافة هاش القاموس (مستقل عن الترتيب)
            var paramHash = 0;
            foreach (var kvp in Parameters)
            {
                paramHash ^= HashCode.Combine(
                    kvp.Key.ToLowerInvariant(),
                    kvp.Value);
            }
            hash.Add(paramHash);

            return hash.ToHashCode();

        }
    
    }

}
