namespace BlackwaterSoftware.Common.Extensions
{
    /// <summary>
    /// Provides reusable extension methods for numeric operations.
    /// </summary>
    public static class NumericExtensions
    {
        #region Integer Helpers

        /// <summary>
        /// Determines whether an integer is even.
        /// </summary>
        public static bool IsEven(this int self)
            => self % 2 == 0;

        /// <summary>
        /// Determines whether an integer is odd.
        /// </summary>
        public static bool IsOdd(this int self)
            => self % 2 != 0;

        /// <summary>
        /// Determines whether an integer is positive.
        /// </summary>
        public static bool IsPositive(this int self)
            => self > 0;

        /// <summary>
        /// Determines whether an integer is negative.
        /// </summary>
        public static bool IsNegative(this int self)
            => self < 0;

        /// <summary>
        /// Determines whether an integer is zero.
        /// </summary>
        public static bool IsZero(this int self)
            => self == 0;

        /// <summary>
        /// Returns the absolute value of an integer.
        /// </summary>
        public static int Abs(this int self)
            => Math.Abs(self);

        #endregion

        #region Long Helpers

        /// <summary>
        /// Determines whether a long is positive.
        /// </summary>
        public static bool IsPositive(this long self)
            => self > 0;

        /// <summary>
        /// Determines whether a long is negative.
        /// </summary>
        public static bool IsNegative(this long self)
            => self < 0;

        /// <summary>
        /// Determines whether a long is zero.
        /// </summary>
        public static bool IsZero(this long self)
            => self == 0;

        #endregion

        #region Decimal Helpers

        /// <summary>
        /// Determines whether a decimal is positive.
        /// </summary>
        public static bool IsPositive(this decimal self)
            => self > 0;

        /// <summary>
        /// Determines whether a decimal is negative.
        /// </summary>
        public static bool IsNegative(this decimal self)
            => self < 0;

        /// <summary>
        /// Determines whether a decimal is zero.
        /// </summary>
        public static bool IsZero(this decimal self)
            => self == 0m;

        /// <summary>
        /// Determines whether a decimal falls within an inclusive range.
        /// </summary>
        public static bool IsBetween(this decimal self, decimal min, decimal max)
            => min <= max && self >= min && self <= max;

        /// <summary>
        /// Restricts a decimal to an inclusive range.
        /// </summary>
        public static decimal Clamp(this decimal self, decimal min, decimal max)
        {
            if (min > max)
                throw new ArgumentException(
                    "Minimum must be on or before maximum.");

            return Math.Clamp(self, min, max);
        }

        /// <summary>
        /// Rounds a decimal using the specified midpoint rounding strategy.
        /// </summary>
        public static decimal Round(
            this decimal self,
            int decimals = 2,
            MidpointRounding mode = MidpointRounding.ToEven)
            => Math.Round(self, decimals, mode);

        /// <summary>
        /// Rounds a decimal upwards to the specified number of decimal places.
        /// </summary>
        public static decimal RoundUp(this decimal self, int decimals = 2)
        {
            if (decimals < 0 || decimals > 28)
                throw new ArgumentOutOfRangeException(nameof(decimals));

            var factor = (decimal)Math.Pow(10, decimals);

            return Math.Ceiling(self * factor) / factor;
        }

        /// <summary>
        /// Rounds a decimal downwards to the specified number of decimal places.
        /// </summary>
        public static decimal RoundDown(this decimal self, int decimals = 2)
        {
            if (decimals < 0 || decimals > 28)
                throw new ArgumentOutOfRangeException(nameof(decimals));

            var factor = (decimal)Math.Pow(10, decimals);

            return Math.Floor(self * factor) / factor;
        }

        /// <summary>
        /// Calculates what percentage of a total this decimal represents.
        /// </summary>
        public static decimal PercentageOf(this decimal self, decimal total)
        {
            if (total == 0)
                throw new DivideByZeroException("Total cannot be zero.");

            return self / total * 100m;
        }

        /// <summary>
        /// Calculates a percentage of this decimal.
        /// </summary>
        public static decimal CalculatePercentage(this decimal self, decimal percentage)
            => self * percentage / 100m;

        /// <summary>
        /// Adds a percentage to this decimal.
        /// </summary>
        public static decimal AddPercentage(this decimal self, decimal percentage)
            => self + self.CalculatePercentage(percentage);

        /// <summary>
        /// Subtracts a percentage from this decimal.
        /// </summary>
        public static decimal SubtractPercentage(this decimal self, decimal percentage)
            => self - self.CalculatePercentage(percentage);

        #endregion

        #region Double Helpers

        /// <summary>
        /// Determines whether a double is positive.
        /// </summary>
        public static bool IsPositive(this double self)
            => self > 0;

        /// <summary>
        /// Determines whether a double is negative.
        /// </summary>
        public static bool IsNegative(this double self)
            => self < 0;

        /// <summary>
        /// Determines whether a double is zero.
        /// </summary>
        public static bool IsZero(this double self)
            => self == 0d;

        /// <summary>
        /// Determines whether a double is finite.
        /// </summary>
        public static bool IsFinite(this double self)
            => double.IsFinite(self);

        /// <summary>
        /// Determines whether a double is NaN.
        /// </summary>
        public static bool IsNaN(this double self)
            => double.IsNaN(self);

        /// <summary>
        /// Determines whether a double is positive or negative infinity.
        /// </summary>
        public static bool IsInfinity(this double self)
            => double.IsInfinity(self);

        /// <summary>
        /// Determines whether two double values are approximately equal.
        /// </summary>
        public static bool IsApproximatelyEqualTo(this double self, double other, double tolerance = 0.000001d)
        {
            if (tolerance < 0 || !double.IsFinite(tolerance))
                throw new ArgumentOutOfRangeException(nameof(tolerance));

            if (self.Equals(other))
                return true;

            if (!double.IsFinite(self) || !double.IsFinite(other))
                return false;

            return Math.Abs(self - other) <= tolerance;
        }

        /// <summary>
        /// Restricts a double to an inclusive range.
        /// </summary>
        public static double Clamp(this double self, double min, double max)
        {
            if (double.IsNaN(self))
                throw new ArgumentOutOfRangeException(nameof(self));

            if (min > max)
                throw new ArgumentException(
                    "Minimum must be on or before maximum.");

            return Math.Clamp(self, min, max);
        }

        #endregion

        #region Float Helpers

        /// <summary>
        /// Determines whether a float is finite.
        /// </summary>
        public static bool IsFinite(this float self)
            => float.IsFinite(self);

        /// <summary>
        /// Determines whether a float is zero.
        /// </summary>
        public static bool IsZero(this float self)
            => self == 0f;

        /// <summary>
        /// Determines whether a float is positive.
        /// </summary>
        public static bool IsPositive(this float self)
            => self > 0f;

        /// <summary>
        /// Determines whether a float is negative.
        /// </summary>
        public static bool IsNegative(this float self)
            => self < 0f;

        #endregion

        #region General Numeric Helpers

        /// <summary>
        /// Converts a numeric value to a percentage representation.
        /// </summary>
        public static decimal ToPercentage(this decimal self, int decimalPlaces = 2)
            => Math.Round(self * 100m, decimalPlaces);

        /// <summary>
        /// Determines whether a value falls within an inclusive range.
        /// </summary>
        public static bool IsBetween(this int self, int min, int max)
            => min <= max && self >= min && self <= max;

        /// <summary>
        /// Restricts an integer to an inclusive range.
        /// </summary>
        public static int Clamp(this int self, int min, int max)
        {
            if (min > max)
                throw new ArgumentException("Minimum must be on or before maximum.");

            return Math.Clamp(self, min, max);
        }

        /// <summary>
        /// Returns the sign of an integer.
        /// </summary>
        public static int Sign(this int self)
            => Math.Sign(self);

        #endregion
    }
}
