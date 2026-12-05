
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal static class GooglePem
    {
        public static string? Extract(string pem, params string[] labels)
        {
            ReadOnlySpan<char> remaining = pem.AsSpan();
            while (PemEncoding.TryFind(remaining, out PemFields fields))
            {
                ReadOnlySpan<char> label = remaining[fields.Label];
                foreach (string expected in labels)
                    if (label.Equals(expected, StringComparison.Ordinal)) 
                        return remaining[..fields.Location.End].ToString();
                remaining = remaining[fields.Location.End..];
            }
            return null;
        }
    }


}
