namespace BlackwaterSoftware.Common.Extensions
{
    /// <summary>
    /// Provides reusable extension methods for collection operations.
    /// </summary>
    public static class CollectionExtensions
    {
        #region Null Helpers

        /// <summary>
        /// Determines whether a collection is null or empty.
        /// </summary>
        public static bool IsNullOrEmpty<T>(this ICollection<T>? self)
            => self is null || self.Count == 0;

        /// <summary>
        /// Determines whether a collection contains items.
        /// </summary>
        public static bool IsNotNullOrEmpty<T>(this ICollection<T>? self)
            => self is { Count: > 0 };

        /// <summary>
        /// Determines whether a read-only collection is null or empty.
        /// </summary>
        public static bool IsNullOrEmpty<T>(this IReadOnlyCollection<T>? self)
            => self is null || self.Count == 0;

        /// <summary>
        /// Determines whether a read-only collection contains items.
        /// </summary>
        public static bool IsNotNullOrEmpty<T>(this IReadOnlyCollection<T>? self)
            => self is { Count: > 0 };

        /// <summary>
        /// Returns the collection or an empty list if null.
        /// </summary>
        public static ICollection<T> EmptyIfNull<T>(this ICollection<T>? self)
            => self ?? new List<T>();

        /// <summary>
        /// Returns a read-only collection or an empty collection if null.
        /// </summary>
        public static IReadOnlyCollection<T> EmptyIfNull<T>(this IReadOnlyCollection<T>? self)
            => self ?? Array.Empty<T>();

        #endregion

        #region Count Helpers

        /// <summary>
        /// Determines whether a collection contains more than
        /// the specified number of items.
        /// </summary>
        public static bool HasMoreThan<T>(this ICollection<T> self, int count)
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentOutOfRangeException.ThrowIfNegative(count);

            return self.Count > count;
        }

        /// <summary>
        /// Determines whether a collection contains fewer than
        /// the specified number of items.
        /// </summary>
        public static bool HasFewerThan<T>(this ICollection<T> self, int count)
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentOutOfRangeException.ThrowIfNegative(count);

            return self.Count < count;
        }

        /// <summary>
        /// Determines whether a collection contains exactly
        /// the specified number of items.
        /// </summary>
        public static bool HasExactly<T>(this ICollection<T> self, int count)
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentOutOfRangeException.ThrowIfNegative(count);

            return self.Count == count;
        }

        #endregion

        #region Modification Helpers

        /// <summary>
        /// Adds an item to the collection when it is not null.
        /// </summary>
        public static void AddIfNotNull<T>(this ICollection<T> self, T? item) where T : class
        {
            ArgumentNullException.ThrowIfNull(self);

            if (item is not null)
                self.Add(item);
        }

        /// <summary>
        /// Adds multiple items to a collection when the source is not null.
        /// </summary>
        public static void AddRangeIfNotNull<T>(this ICollection<T> self, IEnumerable<T>? items)
        {
            ArgumentNullException.ThrowIfNull(self);

            if (items is null)
                return;

            foreach (var item in items)
                self.Add(item);
        }

        /// <summary>
        /// Removes all items matching the specified predicate.
        /// </summary>
        /// <returns>The number of items removed.</returns>
        public static int RemoveWhere<T>(this ICollection<T> self, Func<T, bool> predicate)
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentNullException.ThrowIfNull(predicate);

            var itemsToRemove = self
                .Where(predicate)
                .ToList();

            foreach (var item in itemsToRemove)
                self.Remove(item);

            return itemsToRemove.Count;
        }

        #endregion

        #region Conversion Helpers

        /// <summary>
        /// Creates a list from the collection.
        /// Returns an empty list if the collection is null.
        /// </summary>
        public static List<T> ToSafeList<T>(this IEnumerable<T>? self)
            => self?.ToList() ?? new List<T>();

        /// <summary>
        /// Creates an array from the collection.
        /// Returns an empty array if the collection is null.
        /// </summary>
        public static T[] ToSafeArray<T>(this IEnumerable<T>? self)
            => self?.ToArray() ?? Array.Empty<T>();

        #endregion
    }
}
