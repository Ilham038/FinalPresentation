using System.Text;
using System.Text.RegularExpressions;

namespace BakuElectronicsApp.Helpers.Extensions
{
    public static class SlugExtension
    {
        public static string GenerateSlug(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            value = value.Trim().ToLowerInvariant();

            var map = new Dictionary<char, char>
            {
                ['ə'] = 'e',
                ['ü'] = 'u',
                ['ö'] = 'o',
                ['ğ'] = 'g',
                ['ş'] = 's',
                ['ç'] = 'c',
                ['ı'] = 'i'
            };

            var builder = new StringBuilder();

            foreach (char c in value)
            {
                if (map.ContainsKey(c))
                    builder.Append(map[c]);
                else
                    builder.Append(c);
            }

            value = builder.ToString();
            value = Regex.Replace(value, @"[^a-z0-9\s-]", "");
            value = Regex.Replace(value, @"\s+", "-");
            value = Regex.Replace(value, @"-+", "-");

            return value.Trim('-');
        }
    }
}
