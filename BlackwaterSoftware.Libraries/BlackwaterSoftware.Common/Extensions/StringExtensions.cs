using System.Globalization;
using System.Text.RegularExpressions;
using System.Text;

namespace BlackwaterSoftware.Common.Extensions
{
    /// <summary>
    /// Provides reusable extension methods for string operations.
    /// </summary>
    public static partial class StringExtensions
    {
        /// <summary>
        /// Determines whether a string is null or empty.
        /// </summary>
        public static bool IsNullOrEmpty(this string? value)
            => string.IsNullOrEmpty(value);

        /// <summary>
        /// Determines whether a string is null, empty or whitespace.
        /// </summary>
        public static bool IsNullOrWhiteSpace(this string? value)
            => string.IsNullOrWhiteSpace(value);

        /// <summary>
        /// Returns the original value or an empty string if null.
        /// </summary>
        public static string OrEmpty(this string? value)
            => value ?? string.Empty;

        /// <summary>
        /// Returns a default value if the string is null or whitespace.
        /// </summary>
        public static string OrDefault(this string? value, string defaultValue)
            => string.IsNullOrWhiteSpace(value) ? defaultValue : value;

        /// <summary>
        /// Removes leading and trailing whitespace.
        /// </summary>
        public static string TrimSafe(this string? value)
            => value?.Trim() ?? string.Empty;

        /// <summary>
        /// Converts a string to title case.
        /// </summary>
        public static string ToTitleCase(this string? value, CultureInfo? culture = null)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            culture ??= CultureInfo.CurrentCulture;

            return culture.TextInfo.ToTitleCase(
                value.Trim().ToLower(culture));
        }

        /// <summary>
        /// Converts a string to uppercase using invariant culture.
        /// </summary>
        public static string ToUpperInvariantSafe(this string? value)
            => value?.ToUpperInvariant() ?? string.Empty;

        /// <summary>
        /// Converts a string to lowercase using invariant culture.
        /// </summary>
        public static string ToLowerInvariantSafe(this string? value)
            => value?.ToLowerInvariant() ?? string.Empty;

        /// <summary>
        /// Truncates a string to a maximum length.
        /// </summary>
        public static string Truncate(this string? value, int maxLength, string suffix = "...")
        {
            ArgumentOutOfRangeException.ThrowIfNegative(maxLength);
            ArgumentNullException.ThrowIfNull(suffix);

            if (string.IsNullOrEmpty(value))
                return string.Empty;

            if (value.Length <= maxLength)
                return value;

            if (suffix.Length >= maxLength)
                return suffix[..maxLength];

            return value[..(maxLength - suffix.Length)] + suffix;
        }

        /// <summary>
        /// Removes all whitespace characters from a string.
        /// </summary>
        public static string RemoveWhitespace(this string? value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            return string.Concat(value.Where(
                character => !char.IsWhiteSpace(character)));
        }

        /// <summary>
        /// Removes all non-alphanumeric characters.
        /// </summary>
        public static string RemoveSpecialCharacters(this string? value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            return new string(value.Where(
                character => char.IsLetterOrDigit(character)).ToArray());
        }

        /// <summary>
        /// Replaces multiple consecutive whitespace characters
        /// with a single space.
        /// </summary>
        public static string NormaliseWhitespace(this string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            return MultipleWhitespaceRegex()
                .Replace(value.Trim(), " ");
        }

        /// <summary>
        /// Determines whether a string contains another string,
        /// ignoring case.
        /// </summary>
        public static bool ContainsIgnoreCase(this string? value, string? searchValue)
        {
            if (value is null || searchValue is null)
                return false;

            return value.Contains(
                searchValue,
                StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Removes a specified prefix if present.
        /// </summary>
        public static string RemovePrefix(this string? value, string prefix, StringComparison comparison = StringComparison.Ordinal)
        {
            ArgumentNullException.ThrowIfNull(prefix);

            if (value is null)
                return string.Empty;

            return value.StartsWith(prefix, comparison)
                ? value[prefix.Length..]
                : value;
        }

        /// <summary>
        /// Removes a specified suffix if present.
        /// </summary>
        public static string RemoveSuffix(this string? value, string suffix, StringComparison comparison = StringComparison.Ordinal)
        {
            ArgumentNullException.ThrowIfNull(suffix);

            if (value is null)
                return string.Empty;

            return value.EndsWith(suffix, comparison)
                ? value[..^suffix.Length]
                : value;
        }

        /// <summary>
        /// Converts a string into a URL-friendly slug.
        /// </summary>
        public static string ToSlug(this string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            string normalised = value
                .Normalize(NormalizationForm.FormD);

            var builder = new StringBuilder();

            foreach (char character in normalised)
            {
                var category = CharUnicodeInfo.GetUnicodeCategory(character);

                if (category == UnicodeCategory.NonSpacingMark)
                    continue;

                if (char.IsLetterOrDigit(character))
                {
                    builder.Append(char.ToLowerInvariant(character));
                }
                else if (builder.Length > 0 &&
                         builder[^1] != '-')
                {
                    builder.Append('-');
                }
            }

            return builder.ToString().Trim('-');
        }

        /// <summary>
        /// Converts a string into a filename-safe value.
        /// </summary>
        public static string ToSafeFileName(this string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            char[] invalidCharacters =
                Path.GetInvalidFileNameChars();

            var builder = new StringBuilder(value.Length);

            foreach (char character in value)
            {
                builder.Append(
                    invalidCharacters.Contains(character)
                        ? '_'
                        : character);
            }

            return builder.ToString().Trim();
        }

        /// <summary>
        /// Determines whether a string is a valid email address
        /// using .NET email address parsing.
        /// </summary>
        public static bool IsValidEmail(this string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            try
            {
                var address =
                    new System.Net.Mail.MailAddress(value);

                return address.Address.Equals(
                    value.Trim(),
                    StringComparison.OrdinalIgnoreCase);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        /// <summary>
        /// Counts the number of occurrences of a substring.
        /// </summary>
        public static int CountOccurrences(this string? value, string searchValue, StringComparison comparison = StringComparison.Ordinal)
        {
            ArgumentException.ThrowIfNullOrEmpty(searchValue);

            if (string.IsNullOrEmpty(value))
                return 0;

            int count = 0;
            int position = 0;

            while ((position = value.IndexOf(
                searchValue,
                position,
                comparison)) >= 0)
            {
                count++;
                position += searchValue.Length;
            }

            return count;
        }

        /// <summary>
        /// Reverses a string by Unicode text elements.
        /// </summary>
        public static string Reverse(this string? value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            var elements = new List<string>();

            TextElementEnumerator enumerator =
                StringInfo.GetTextElementEnumerator(value);

            while (enumerator.MoveNext())
            {
                elements.Add(enumerator.GetTextElement());
            }

            elements.Reverse();

            return string.Concat(elements);
        }

        [GeneratedRegex(@"\s+")]
        private static partial Regex MultipleWhitespaceRegex();
    }
}
