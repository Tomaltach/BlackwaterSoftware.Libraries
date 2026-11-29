namespace BlackwaterSoftware.Common.Extensions
{
    /// <summary>
    /// Provides reusable extension methods for DateTimeOffset operations.
    /// </summary>
    public static class DateTimeOffsetExtensions
    {
        #region Date Comparisons

        /// <summary>
        /// Determines whether this value represents the same instant as another value.
        /// </summary>
        public static bool IsSameInstant(this DateTimeOffset self, DateTimeOffset other)
            => self.UtcDateTime == other.UtcDateTime;

        /// <summary>
        /// Determines whether two values have the same calendar date
        /// at their respective stored offsets.
        /// </summary>
        public static bool IsSameDate(this DateTimeOffset self, DateTimeOffset other)
            => self.Date == other.Date;

        /// <summary>
        /// Determines whether this value falls between two other values,
        /// including both boundaries.
        /// </summary>
        public static bool IsBetween(this DateTimeOffset self, DateTimeOffset start, DateTimeOffset end)
            => start <= end && self >= start && self <= end;

        /// <summary>
        /// Determines whether this value falls strictly between
        /// two other values.
        /// </summary>
        public static bool IsBetweenExclusive(this DateTimeOffset self, DateTimeOffset start, DateTimeOffset end)
            => start < end && self > start && self < end;

        /// <summary>
        /// Determines whether this value is earlier than the current instant.
        /// </summary>
        public static bool IsInThePast(this DateTimeOffset self)
            => self < DateTimeOffset.UtcNow;

        /// <summary>
        /// Determines whether this value is later than the current instant.
        /// </summary>
        public static bool IsInTheFuture(this DateTimeOffset self)
            => self > DateTimeOffset.UtcNow;

        /// <summary>
        /// Determines whether this value is within a specified
        /// number of minutes from the current instant.
        /// </summary>
        public static bool IsWithinMinutes(this DateTimeOffset self, double minutes)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(minutes);

            return Math.Abs(
                (self - DateTimeOffset.UtcNow).TotalMinutes) <= minutes;
        }

        #endregion

        #region Calendar Comparisons

        /// <summary>
        /// Determines whether this value falls on the current UTC calendar day.
        /// </summary>
        public static bool IsTodayUtc(this DateTimeOffset self)
            => self.UtcDateTime.Date == DateTime.UtcNow.Date;

        /// <summary>
        /// Determines whether this value falls on yesterday's UTC calendar day.
        /// </summary>
        public static bool IsYesterdayUtc(this DateTimeOffset self)
            => self.UtcDateTime.Date == DateTime.UtcNow.Date.AddDays(-1);

        /// <summary>
        /// Determines whether this value falls on tomorrow's UTC calendar day.
        /// </summary>
        public static bool IsTomorrowUtc(this DateTimeOffset self)
            => self.UtcDateTime.Date == DateTime.UtcNow.Date.AddDays(1);

        /// <summary>
        /// Determines whether this value falls on a Saturday or Sunday
        /// at its stored offset.
        /// </summary>
        public static bool IsWeekend(this DateTimeOffset self)
            => self.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

        /// <summary>
        /// Determines whether this value falls on a weekday
        /// at its stored offset.
        /// </summary>
        public static bool IsWorkDay(this DateTimeOffset self)
            => self.DayOfWeek
                is not DayOfWeek.Saturday
                and not DayOfWeek.Sunday;

        #endregion

        #region Calendar Boundaries

        /// <summary>
        /// Returns the beginning of the calendar day at the stored offset.
        /// </summary>
        public static DateTimeOffset StartOfDay(this DateTimeOffset self)
            => new(
                self.Year,
                self.Month,
                self.Day,
                0, 0, 0,
                self.Offset);

        /// <summary>
        /// Returns the final tick of the calendar day at the stored offset.
        /// </summary>
        public static DateTimeOffset EndOfDay(this DateTimeOffset self)
            => self.StartOfDay().AddDays(1).AddTicks(-1);

        /// <summary>
        /// Returns the beginning of the calendar month at the stored offset.
        /// </summary>
        public static DateTimeOffset StartOfMonth(this DateTimeOffset self)
            => new(
                self.Year,
                self.Month,
                1,
                0, 0, 0,
                self.Offset);

        /// <summary>
        /// Returns the final tick of the calendar month at the stored offset.
        /// </summary>
        public static DateTimeOffset EndOfMonth(this DateTimeOffset self)
            => self.StartOfMonth().AddMonths(1).AddTicks(-1);

        /// <summary>
        /// Returns the beginning of the calendar year at the stored offset.
        /// </summary>
        public static DateTimeOffset StartOfYear(this DateTimeOffset self)
            => new(
                self.Year,
                1,
                1,
                0, 0, 0,
                self.Offset);

        /// <summary>
        /// Returns the final tick of the calendar year at the stored offset.
        /// </summary>
        public static DateTimeOffset EndOfYear(this DateTimeOffset self)
            => self.StartOfYear().AddYears(1).AddTicks(-1);

        #endregion

        #region Unix Timestamps

        /// <summary>
        /// Converts this value to a Unix timestamp in seconds.
        /// </summary>
        public static long ToUnixTimestampSeconds(this DateTimeOffset self)
            => self.ToUnixTimeSeconds();

        /// <summary>
        /// Converts this value to a Unix timestamp in milliseconds.
        /// </summary>
        public static long ToUnixTimestampMilliseconds(this DateTimeOffset self)
            => self.ToUnixTimeMilliseconds();

        #endregion

        #region Time Zone Conversion

        /// <summary>
        /// Converts this value to UTC.
        /// </summary>
        public static DateTimeOffset ToUtc(this DateTimeOffset self)
            => self.ToUniversalTime();

        /// <summary>
        /// Converts this value to the specified time zone.
        /// </summary>
        public static DateTimeOffset ToTimeZone(this DateTimeOffset self, TimeZoneInfo timeZone)
        {
            ArgumentNullException.ThrowIfNull(timeZone);

            return TimeZoneInfo.ConvertTime(self, timeZone);
        }

        /// <summary>
        /// Converts this value to the local machine's time zone.
        /// </summary>
        public static DateTimeOffset ToLocalTimeZone(this DateTimeOffset self)
            => TimeZoneInfo.ConvertTime(
                self,
                TimeZoneInfo.Local);

        #endregion

        #region Time Adjustments

        /// <summary>
        /// Returns the beginning of the minute.
        /// </summary>
        public static DateTimeOffset TruncateToMinute(this DateTimeOffset self)
            => new(
                self.Year,
                self.Month,
                self.Day,
                self.Hour,
                self.Minute,
                0,
                self.Offset);

        /// <summary>
        /// Returns the beginning of the second.
        /// </summary>
        public static DateTimeOffset TruncateToSecond(this DateTimeOffset self)
            => new(
                self.Year,
                self.Month,
                self.Day,
                self.Hour,
                self.Minute,
                self.Second,
                self.Offset);

        /// <summary>
        /// Rounds this value to the nearest minute.
        /// </summary>
        public static DateTimeOffset RoundToMinute(this DateTimeOffset self)
        {
            var truncated = self.TruncateToMinute();

            return self.Second >= 30
                ? truncated.AddMinutes(1)
                : truncated;
        }

        #endregion

        #region DateTime Conversion

        /// <summary>
        /// Converts this value to a UTC DateTime.
        /// </summary>
        public static DateTime ToDateTimeUtc(this DateTimeOffset self)
            => self.UtcDateTime;

        /// <summary>
        /// Converts this value to a DateTime using its stored offset's
        /// local clock time. The resulting Kind is Unspecified.
        /// </summary>
        public static DateTime ToDateTimeUnspecified(this DateTimeOffset self)
            => DateTime.SpecifyKind(
                self.DateTime,
                DateTimeKind.Unspecified);

        #endregion
    }
}
