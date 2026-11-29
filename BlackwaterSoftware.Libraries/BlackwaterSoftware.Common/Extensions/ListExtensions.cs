namespace BlackwaterSoftware.Common.Extensions
{
    /// <summary>
    /// Provides reusable extension methods for List operations.
    /// </summary>
    public static class ListExtensions
    {
        #region Add Helpers

        /// <summary>
        /// Adds an item to the list only if it does not already exist.
        /// </summary>
        public static bool AddIfNotExists<T>(this List<T> self, T item)
        {
            ArgumentNullException.ThrowIfNull(self);

            if (self.Contains(item))
                return false;

            self.Add(item);
            return true;
        }

        /// <summary>
        /// Adds multiple items that do not already exist in the list.
        /// </summary>
        /// <returns>The number of items added.</returns>
        public static int AddRangeIfNotExists<T>(this List<T> self, IEnumerable<T> items)
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentNullException.ThrowIfNull(items);

            var added = 0;

            foreach (var item in items)
            {
                if (self.AddIfNotExists(item))
                    added++;
            }

            return added;
        }

        /// <summary>
        /// Inserts an item at the specified position only if it does not exist.
        /// </summary>
        public static bool InsertIfNotExists<T>(this List<T> self, int index, T item)
        {
            ArgumentNullException.ThrowIfNull(self);

            if (self.Contains(item))
                return false;

            self.Insert(index, item);
            return true;
        }

        #endregion

        #region Index Helpers

        /// <summary>
        /// Retrieves an item at the specified index.
        /// Returns default when the index is outside the list boundaries.
        /// </summary>
        public static T? GetSafe<T>(this List<T> self, int index)
        {
            ArgumentNullException.ThrowIfNull(self);

            return index >= 0 && index < self.Count
                ? self[index]
                : default;
        }

        /// <summary>
        /// Determines whether an index is valid for the list.
        /// </summary>
        public static bool IsValidIndex<T>(this List<T> self, int index)
        {
            ArgumentNullException.ThrowIfNull(self);

            return index >= 0 && index < self.Count;
        }

        /// <summary>
        /// Moves an item from one index to another.
        /// </summary>
        public static void Move<T>(this List<T> self, int oldIndex, int newIndex)
        {
            ArgumentNullException.ThrowIfNull(self);

            if (oldIndex < 0 || oldIndex >= self.Count)
                throw new ArgumentOutOfRangeException(nameof(oldIndex));

            if (newIndex < 0 || newIndex >= self.Count)
                throw new ArgumentOutOfRangeException(nameof(newIndex));

            if (oldIndex == newIndex)
                return;

            var item = self[oldIndex];

            self.RemoveAt(oldIndex);
            self.Insert(newIndex, item);
        }

        /// <summary>
        /// Swaps two items in the list.
        /// </summary>
        public static void Swap<T>(this List<T> self, int firstIndex, int secondIndex)
        {
            ArgumentNullException.ThrowIfNull(self);

            if (firstIndex < 0 || firstIndex >= self.Count)
                throw new ArgumentOutOfRangeException(nameof(firstIndex));

            if (secondIndex < 0 || secondIndex >= self.Count)
                throw new ArgumentOutOfRangeException(nameof(secondIndex));

            if (firstIndex == secondIndex)
                return;

            (self[firstIndex], self[secondIndex]) =
                (self[secondIndex], self[firstIndex]);
        }

        #endregion

        #region Removal Helpers

        /// <summary>
        /// Removes duplicate items from the list.
        /// Retains the first occurrence of each item.
        /// </summary>
        /// <returns>The number of items removed.</returns>
        public static int RemoveDuplicates<T>(this List<T> self, IEqualityComparer<T>? comparer = null)
        {
            ArgumentNullException.ThrowIfNull(self);

            var unique = new HashSet<T>(comparer);
            var removed = 0;

            for (var i = self.Count - 1; i >= 0; i--)
            {
                if (unique.Add(self[i]))
                    continue;

                self.RemoveAt(i);
                removed++;
            }

            return removed;
        }

        /// <summary>
        /// Removes all items matching the specified predicate.
        /// </summary>
        /// <returns>The number of items removed.</returns>
        public static int RemoveWhere<T>(this List<T> self, Predicate<T> predicate)
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentNullException.ThrowIfNull(predicate);

            return self.RemoveAll(predicate);
        }

        /// <summary>
        /// Removes an item if it exists in the list.
        /// </summary>
        public static bool RemoveIfExists<T>(this List<T> self, T item)
        {
            ArgumentNullException.ThrowIfNull(self);

            return self.Remove(item);
        }

        #endregion

        #region Replacement Helpers

        /// <summary>
        /// Replaces all occurrences of an item with another item.
        /// </summary>
        /// <returns>The number of items replaced.</returns>
        public static int Replace<T>(this List<T> self, T oldItem, T newItem, IEqualityComparer<T>? comparer = null)
        {
            ArgumentNullException.ThrowIfNull(self);

            comparer ??= EqualityComparer<T>.Default;

            var replaced = 0;

            for (var i = 0; i < self.Count; i++)
            {
                if (!comparer.Equals(self[i], oldItem))
                    continue;

                self[i] = newItem;
                replaced++;
            }

            return replaced;
        }

        /// <summary>
        /// Replaces the item at the specified index.
        /// </summary>
        public static void ReplaceAt<T>(this List<T> self, int index, T item)
        {
            ArgumentNullException.ThrowIfNull(self);

            if (index < 0 || index >= self.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            self[index] = item;
        }

        #endregion

        #region Sorting Helpers

        /// <summary>
        /// Sorts the list using a specified property selector.
        /// </summary>
        public static void SortBy<T, TKey>(
            this List<T> self,
            Func<T, TKey> selector,
            bool descending = false,
            IComparer<TKey>? comparer = null)
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentNullException.ThrowIfNull(selector);

            comparer ??= Comparer<TKey>.Default;

            self.Sort((first, second) =>
            {
                var result = comparer.Compare(
                    selector(first),
                    selector(second));

                return descending ? -result : result;
            });
        }

        #endregion

        #region Utility Helpers

        /// <summary>
        /// Clears the list and returns the number of items removed.
        /// </summary>
        public static int ClearAndCount<T>(this List<T> self)
        {
            ArgumentNullException.ThrowIfNull(self);

            var count = self.Count;

            self.Clear();

            return count;
        }

        /// <summary>
        /// Creates a shallow copy of the list.
        /// </summary>
        public static List<T> Clone<T>(this List<T> self)
        {
            ArgumentNullException.ThrowIfNull(self);

            return new List<T>(self);
        }

        /// <summary>
        /// Determines whether the list contains an item matching
        /// the specified predicate.
        /// </summary>
        public static bool ContainsAny<T>(this List<T> self, Predicate<T> predicate)
        {
            ArgumentNullException.ThrowIfNull(self);
            ArgumentNullException.ThrowIfNull(predicate);

            return self.Exists(predicate);
        }

        #endregion
    }
}
