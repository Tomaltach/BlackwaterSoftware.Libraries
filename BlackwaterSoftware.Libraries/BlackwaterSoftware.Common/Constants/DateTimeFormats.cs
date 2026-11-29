namespace BlackwaterSoftware.Common.Constants
{
    /// <summary>
    /// Standard date and time format strings for consistent formatting
    /// across applications.
    /// </summary>
    public static class DateTimeFormats
    {
        // ============================================================
        // ISO 8601 FORMATS
        // ============================================================

        /// <summary>
        /// ISO 8601 date: 2026-11-28
        /// </summary>
        public const string IsoDate = "yyyy-MM-dd";

        /// <summary>
        /// ISO 8601 time: 23:05:30
        /// </summary>
        public const string IsoTime = "HH:mm:ss";

        /// <summary>
        /// ISO 8601 date and time: 2026-11-28T23:05:30
        /// </summary>
        public const string IsoDateTime = "yyyy-MM-ddTHH:mm:ss";

        /// <summary>
        /// ISO 8601 date and time with milliseconds.
        /// Example: 2026-11-28T23:05:30.123
        /// </summary>
        public const string IsoDateTimeMilliseconds = "yyyy-MM-ddTHH:mm:ss.fff";

        /// <summary>
        /// ISO 8601 UTC date and time.
        /// Example: 2026-11-28T23:05:30Z
        /// </summary>
        public const string IsoUtcDateTime = "yyyy-MM-ddTHH:mm:ssZ";

        /// <summary>
        /// ISO 8601 UTC date and time with milliseconds.
        /// Example: 2026-11-28T23:05:30.123Z
        /// </summary>
        public const string IsoUtcDateTimeMilliseconds = "yyyy-MM-ddTHH:mm:ss.fffZ";

        /// <summary>
        /// ISO 8601 round-trip format with timezone information.
        /// </summary>
        public const string IsoRoundTrip = "O";

        // ============================================================
        // DATABASE FORMATS
        // ============================================================

        /// <summary>
        /// SQL-friendly date: 2026-11-28
        /// </summary>
        public const string DatabaseDate = "yyyy-MM-dd";

        /// <summary>
        /// SQL-friendly datetime: 2026-11-28 23:05:30
        /// </summary>
        public const string DatabaseDateTime = "yyyy-MM-dd HH:mm:ss";

        /// <summary>
        /// SQL-friendly datetime with milliseconds.
        /// </summary>
        public const string DatabaseDateTimeMilliseconds = "yyyy-MM-dd HH:mm:ss.fff";

        /// <summary>
        /// SQL-friendly datetime with seven fractional second digits.
        /// </summary>
        public const string DatabaseDateTimePrecision = "yyyy-MM-dd HH:mm:ss.fffffff";

        // ============================================================
        // COMMON DISPLAY FORMATS
        // ============================================================

        /// <summary>
        /// Example: 28/11/2026
        /// </summary>
        public const string ShortDate = "dd/MM/yyyy";

        /// <summary>
        /// Example: 28 November 2026
        /// </summary>
        public const string LongDate = "dd MMMM yyyy";

        /// <summary>
        /// Example: Sat, 28 Nov 2026
        /// </summary>
        public const string FriendlyDate = "ddd, dd MMM yyyy";

        /// <summary>
        /// Example: Saturday, 28 November 2026
        /// </summary>
        public const string FullDate = "dddd, dd MMMM yyyy";

        /// <summary>
        /// Example: 28 Nov 2026
        /// </summary>
        public const string MediumDate = "dd MMM yyyy";

        // ============================================================
        // TIME FORMATS
        // ============================================================

        /// <summary>
        /// 24-hour time: 23:05
        /// </summary>
        public const string Time24Hour = "HH:mm";

        /// <summary>
        /// 24-hour time with seconds: 23:05:30
        /// </summary>
        public const string Time24HourWithSeconds = "HH:mm:ss";

        /// <summary>
        /// 12-hour time: 11:05 PM
        /// </summary>
        public const string Time12Hour = "hh:mm tt";

        /// <summary>
        /// 12-hour time with seconds: 11:05:30 PM
        /// </summary>
        public const string Time12HourWithSeconds = "hh:mm:ss tt";

        // ============================================================
        // DATE AND TIME COMBINATIONS
        // ============================================================

        /// <summary>
        /// Example: 28/11/2026 23:05
        /// </summary>
        public const string ShortDateTime = "dd/MM/yyyy HH:mm";

        /// <summary>
        /// Example: 28/11/2026 23:05:30
        /// </summary>
        public const string ShortDateTimeWithSeconds = "dd/MM/yyyy HH:mm:ss";

        /// <summary>
        /// Example: 28 Nov 2026 11:05 PM
        /// </summary>
        public const string FriendlyDateTime = "dd MMM yyyy hh:mm tt";

        /// <summary>
        /// Example: Saturday, 28 November 2026 23:05
        /// </summary>
        public const string FullDateTime = "dddd, dd MMMM yyyy HH:mm";

        // ============================================================
        // FILE AND LOGGING FORMATS
        // ============================================================

        /// <summary>
        /// Suitable for filenames: 20261128
        /// </summary>
        public const string FileDate = "yyyyMMdd";

        /// <summary>
        /// Suitable for filenames: 20261128_230530
        /// </summary>
        public const string FileDateTime = "yyyyMMdd_HHmmss";

        /// <summary>
        /// Suitable for log entries: 2026-11-28 23:05:30.123
        /// </summary>
        public const string LogDateTime = "yyyy-MM-dd HH:mm:ss.fff";

        /// <summary>
        /// Year and month: 2026-11
        /// </summary>
        public const string YearMonth = "yyyy-MM";

        /// <summary>
        /// Year only: 2026
        /// </summary>
        public const string Year = "yyyy";

        // ============================================================
        // SPECIAL FORMATS
        // ============================================================

        /// <summary>
        /// Month and year: November 2026
        /// </summary>
        public const string MonthYear = "MMMM yyyy";

        /// <summary>
        /// Day and month: 28 November
        /// </summary>
        public const string DayMonth = "dd MMMM";

        /// <summary>
        /// Day of week: Saturday
        /// </summary>
        public const string DayOfWeek = "dddd";

        /// <summary>
        /// Month name: November
        /// </summary>
        public const string MonthName = "MMMM";
    }
}
