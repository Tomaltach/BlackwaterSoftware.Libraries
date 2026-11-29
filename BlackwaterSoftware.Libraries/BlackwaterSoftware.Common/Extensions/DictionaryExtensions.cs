namespace BlackwaterSoftware.Common.Extensions
{
    /// <summary>
    /// Provides reusable extension methods for dictionary operations.
    /// </summary>
    public static class DictionaryExtensions
    {
        #region Null Helpers

        /// <summary>
        /// Determines whether a dictionary is null or empty.
        /// </summary>
        public static bool IsNullOrEmpty<TKey, TValue>(this IDictionary<TKey, TValue>? self) where TKey : notnull
            => self is null || self.Count == 0;

        /// <summary>
        /// Determines whether a dictionary contains items.
        /// </summary>
        public static bool IsNotNullOrEmpty<TKey, TValue>(this IDictionary<TKey, TValue>? self) where TKey : notnull
            => self is { Count: > 0 };

        /// <summary>
        /// Returns an empty dictionary when the source is null.
        /// </summary>
        public static IDictionary<TKey, TValue> EmptyIfNull<TKey, TValue>(this IDictionary<TKey, TValue>? self) where TKey : notnull
            => self ?? new Dictionary<TKey, TValue>();

        #endregion

        #region Value Helpers

        /// <summary>
        /// Retrieves a value associated with a key or returns the default value.
        /// </summary>
        public static TValue? GetValueOrDefaultSafe<TKey, TValue>(this IDictionary<TKey, TValue>? self, TKey key) where TKey : notnull
        {
            if (self is null)
                return default;

            return self.TryGetValue(key, out var value)
                ? value
                : default;
        }

        /// <summary>
        /// Retrieves a value associated with a key or returns the supplied fallback.
        /// </summary>
        public static TValue GetValueOrDefaultSafe<TKey, TValue>(
            this IDictionary<TKey, TValue>? self,
            TKey key,
            TValue defaultValue)
            where TKey : notnull
        {
            if (self is null)
                return defaultValue;

            return self.TryGetValue(key, out var value)
                ? value
                : defaultValue;
        }

        /// <summary>
        /// Determines whether a dictionary contains a key with a non-null value.
        /// </summary>
        public static bool ContainsKeyWithValue<TKey, TValue>(
            this IDictionary<TKey, TValue>? self,
            TKey key)
            where TKey : notnull
            => self is not null
                && self.TryGetValue(key, out var value)
                && value is not null;

        /// <summary>
        /// Retrieves a value associated with a key.
        /// Returns false when the dictionary is null or the key does not exist.
        /// </summary>
        public static bool TryGetValueSafe<TKey, TValue>(
            this IDictionary<TKey, TValue>? self,
            TKey key,
            out TValue? value)
            where TKey : notnull
        {
            if (self is not null &&
                self.TryGetValue(key, out var result))
            {
                value = result;
                return true;
            }

            value = default;
            return false;
        }

        #endregion

        #region Add And Update Helpers

        /// <summary>
        /// Adds a key/value pair or updates the existing value.
        /// </summary>
        public static void AddOrUpdate<TKey, TValue>(
            this IDictionary<TKey, TValue> self,
            TKey key,
            TValue value)
            where TKey : notnull
        {
            ArgumentNullException.ThrowIfNull(self);

            self[key] = value;
        }

        /// <summary>
        /// Adds a key/value pair only when the key does not already exist.
        /// </summary>
        public static bool TryAddSafe<TKey, TValue>(
            this IDictionary<TKey, TValue> self,
            TKey key,
            TValue value)
            where TKey : notnull
        {
            ArgumentNullException.ThrowIfNull(self);

            if (self.ContainsKey(key))
                return false;

            self.Add(key, value);
            return true;
        }

        /// <summary>
        /// Adds multiple key/value pairs to the dictionary.
        /// Existing keys are not overwritten.
        /// </summary>
        /// <returns>The number of items successfully added.</returns>
        public static int TryAddRange<TKey, TValue>(
            this IDictionary<TKey, TValue> self,
            IEnumerable<KeyValuePair<TKey, TValue>> items)
            where TKey : notnull
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentNullException.ThrowIfNull(items);

            var added = 0;

            foreach (var item in items)
            {
                if (self.ContainsKey(item.Key))
                    continue;

                self.Add(item.Key, item.Value);
                added++;
            }

            return added;
        }

        /// <summary>
        /// Retrieves an existing value or creates and adds a new value.
        /// </summary>
        public static TValue GetOrAdd<TKey, TValue>(
            this IDictionary<TKey, TValue> self,
            TKey key,
            Func<TKey, TValue> valueFactory)
            where TKey : notnull
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentNullException.ThrowIfNull(valueFactory);

            if (self.TryGetValue(key, out var value))
                return value;

            value = valueFactory(key);

            self.Add(key, value);

            return value;
        }

        #endregion

        #region Removal Helpers

        /// <summary>
        /// Removes all entries matching the specified predicate.
        /// </summary>
        /// <returns>The number of entries removed.</returns>
        public static int RemoveWhere<TKey, TValue>(
            this IDictionary<TKey, TValue> self,
            Func<TKey, TValue, bool> predicate)
            where TKey : notnull
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentNullException.ThrowIfNull(predicate);

            var keysToRemove = self
                .Where(item => predicate(item.Key, item.Value))
                .Select(item => item.Key)
                .ToList();

            foreach (var key in keysToRemove)
                self.Remove(key);

            return keysToRemove.Count;
        }

        #endregion

        #region Conversion Helpers

        /// <summary>
        /// Creates a read-only dictionary from the source dictionary.
        /// </summary>
        public static IReadOnlyDictionary<TKey, TValue> ToReadOnlyDictionary<TKey, TValue>(
            this IDictionary<TKey, TValue> self)
            where TKey : notnull
        {
            ArgumentNullException.ThrowIfNull(self);

            return new Dictionary<TKey, TValue>(self);
        }

        /// <summary>
        /// Creates a dictionary from the source or an empty dictionary if null.
        /// </summary>
        public static Dictionary<TKey, TValue> ToSafeDictionary<TKey, TValue>(
            this IEnumerable<KeyValuePair<TKey, TValue>>? self)
            where TKey : notnull
            => self?.ToDictionary(item => item.Key, item => item.Value)
                ?? new Dictionary<TKey, TValue>();

        #endregion

        #region Key Helpers

        /// <summary>
        /// Determines whether a dictionary contains all specified keys.
        /// </summary>
        public static bool ContainsAllKeys<TKey, TValue>(this IDictionary<TKey, TValue> self, IEnumerable<TKey> keys) where TKey : notnull
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentNullException.ThrowIfNull(keys);

            return keys.All(self.ContainsKey);
        }

        /// <summary>
        /// Determines whether a dictionary contains any of the specified keys.
        /// </summary>
        public static bool ContainsAnyKey<TKey, TValue>(this IDictionary<TKey, TValue> self, IEnumerable<TKey> keys) where TKey : notnull
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentNullException.ThrowIfNull(keys);

            return keys.Any(self.ContainsKey);
        }

        #endregion
    }
}
