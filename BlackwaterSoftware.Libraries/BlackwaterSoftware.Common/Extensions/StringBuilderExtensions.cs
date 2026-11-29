using System.Text;

namespace BlackwaterSoftware.Common.Extensions
{
    /// <summary>
    /// Provides reusable extension methods for StringBuilder operations.
    /// </summary>
    public static class StringBuilderExtensions
    {
        #region Conditional Append Helpers

        /// <summary>
        /// Appends text when the specified condition is true.
        /// </summary>
        public static StringBuilder AppendIf(this StringBuilder self, bool condition, string? value)
        {
            ArgumentNullException.ThrowIfNull(self);

            if (condition)
                self.Append(value);

            return self;
        }

        /// <summary>
        /// Appends a line when the specified condition is true.
        /// </summary>
        public static StringBuilder AppendLineIf(this StringBuilder self, bool condition, string? value = null)
        {
            ArgumentNullException.ThrowIfNull(self);

            if (condition)
                self.AppendLine(value);

            return self;
        }

        /// <summary>
        /// Appends formatted text when the specified condition is true.
        /// </summary>
        public static StringBuilder AppendFormatIf(this StringBuilder self, bool condition, string format, params object?[] args)
        {
            ArgumentNullException.ThrowIfNull(self);

            if (condition)
            {
                ArgumentNullException.ThrowIfNull(format);
                ArgumentNullException.ThrowIfNull(args);

                self.AppendFormat(format, args);
            }

            return self;
        }

        #endregion

        #region Non-Empty Append Helpers

        /// <summary>
        /// Appends text only when it is not null, empty or whitespace.
        /// </summary>
        public static StringBuilder AppendIfNotEmpty(this StringBuilder self, string? value)
        {
            ArgumentNullException.ThrowIfNull(self);

            if (!string.IsNullOrWhiteSpace(value))
                self.Append(value);

            return self;
        }

        /// <summary>
        /// Appends a line only when the supplied text is not null,
        /// empty or whitespace.
        /// </summary>
        public static StringBuilder AppendLineIfNotEmpty(this StringBuilder self, string? value)
        {
            ArgumentNullException.ThrowIfNull(self);

            if (!string.IsNullOrWhiteSpace(value))
                self.AppendLine(value);

            return self;
        }

        #endregion

        #region Clear Helpers

        /// <summary>
        /// Clears the StringBuilder and appends the supplied value.
        /// </summary>
        public static StringBuilder ClearAndAppend(this StringBuilder self, string? value)
        {
            ArgumentNullException.ThrowIfNull(self);

            self.Clear();
            self.Append(value);

            return self;
        }

        /// <summary>
        /// Clears the StringBuilder and appends the supplied line.
        /// </summary>
        public static StringBuilder ClearAndAppendLine(this StringBuilder self, string? value)
        {
            ArgumentNullException.ThrowIfNull(self);

            self.Clear();
            self.AppendLine(value);

            return self;
        }

        #endregion

        #region Join Helpers

        /// <summary>
        /// Appends a collection of values separated by a specified delimiter.
        /// </summary>
        public static StringBuilder AppendJoinIfNotEmpty<T>(this StringBuilder self, string? separator, IEnumerable<T>? values)
        {
            ArgumentNullException.ThrowIfNull(self);

            if (values is null)
                return self;

            var items = values.ToList();

            if (items.Count > 0)
                self.AppendJoin(separator, items);

            return self;
        }

        /// <summary>
        /// Appends a collection of values as individual lines.
        /// </summary>
        public static StringBuilder AppendLines<T>(this StringBuilder self, IEnumerable<T>? values)
        {
            ArgumentNullException.ThrowIfNull(self);

            if (values is null)
                return self;

            foreach (var value in values)
                self.AppendLine(value?.ToString());

            return self;
        }

        #endregion

        #region Formatting Helpers

        /// <summary>
        /// Appends a key/value pair in the format Key: Value.
        /// </summary>
        public static StringBuilder AppendKeyValue(this StringBuilder self, string key, object? value)
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentNullException.ThrowIfNull(key);

            self.Append(key)
                .Append(": ")
                .AppendLine(value?.ToString());

            return self;
        }

        /// <summary>
        /// Appends a section heading followed by a separator line.
        /// </summary>
        public static StringBuilder AppendHeading(
            this StringBuilder self,
            string heading,
            char separator = '-',
            int separatorLength = 40)
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentNullException.ThrowIfNull(heading);

            ArgumentOutOfRangeException.ThrowIfNegative(separatorLength);

            self.AppendLine(heading);
            self.AppendLine(new string(separator, separatorLength));

            return self;
        }

        /// <summary>
        /// Appends text surrounded by a prefix and suffix.
        /// </summary>
        public static StringBuilder AppendWrapped(
            this StringBuilder self,
            string? value,
            string prefix,
            string suffix)
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentNullException.ThrowIfNull(prefix);
            ArgumentNullException.ThrowIfNull(suffix);

            if (string.IsNullOrEmpty(value))
                return self;

            self.Append(prefix)
                .Append(value)
                .Append(suffix);

            return self;
        }

        #endregion

        #region Utility Helpers

        /// <summary>
        /// Determines whether the StringBuilder is null or empty.
        /// </summary>
        public static bool IsNullOrEmpty(this StringBuilder? self)
            => self is null || self.Length == 0;

        /// <summary>
        /// Determines whether the StringBuilder contains text.
        /// </summary>
        public static bool HasValue(this StringBuilder? self)
            => self is { Length: > 0 };

        /// <summary>
        /// Removes trailing whitespace characters.
        /// </summary>
        public static StringBuilder TrimEnd(this StringBuilder self)
        {
            ArgumentNullException.ThrowIfNull(self);

            while (self.Length > 0 &&
                   char.IsWhiteSpace(self[self.Length - 1]))
            {
                self.Length--;
            }

            return self;
        }

        /// <summary>
        /// Removes leading whitespace characters.
        /// </summary>
        public static StringBuilder TrimStart(this StringBuilder self)
        {
            ArgumentNullException.ThrowIfNull(self);

            var start = 0;

            while (start < self.Length &&
                   char.IsWhiteSpace(self[start]))
            {
                start++;
            }

            if (start > 0)
                self.Remove(0, start);

            return self;
        }

        /// <summary>
        /// Removes leading and trailing whitespace characters.
        /// </summary>
        public static StringBuilder Trim(this StringBuilder self)
        {
            ArgumentNullException.ThrowIfNull(self);

            return self.TrimStart().TrimEnd();
        }

        #endregion
    }
}
