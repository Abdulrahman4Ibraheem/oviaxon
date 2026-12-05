
namespace OVIAXON.Infrastructure.Helpers.StringHelpers
{

    internal static class FileStringHelpers
    {
        public static bool IsBase64String(string base64)
        {
            if (string.IsNullOrWhiteSpace(base64))
                return false;
            Span<byte> buffer = new byte[base64.Length];
            return Convert.TryFromBase64String(base64, buffer, out int _);
        }

        public static string GetDllPath(string dllName, string subDirectory = "")
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(dllName);

            string assemblyDirectory = AppContext.BaseDirectory;
            string dllPath = Path.GetFullPath(Path.Combine(assemblyDirectory, subDirectory, dllName));

            if (!File.Exists(dllPath))
            {
                throw new FileNotFoundException($"'{dllName}' DLL file not found in : {dllPath}", dllPath);
            }

            return dllPath;
        }

    }


}
