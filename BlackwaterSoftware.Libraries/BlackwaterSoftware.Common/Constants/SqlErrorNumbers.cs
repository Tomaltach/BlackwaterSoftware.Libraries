namespace BlackwaterSoftware.Common.Constants
{
    /// <summary>
    /// SQL Server error numbers for commonly encountered database errors.
    /// Error numbers are based on SQL Server Database Engine messages,
    /// except where explicitly identified as SqlClient errors.
    /// </summary>
    public static class SqlErrorNumbers
    {
        // ============================================================
        // Duplicate key and constraint violations
        // ============================================================

        /// <summary>
        /// Duplicate key violation on a unique index.
        /// </summary>
        public const int DuplicateKey = 2601;

        /// <summary>
        /// Duplicate key violation on a PRIMARY KEY or UNIQUE constraint.
        /// </summary>
        public const int DuplicatePrimaryKey = 2627;

        /// <summary>
        /// Foreign key, CHECK constraint or other constraint violation.
        /// </summary>
        public const int ConstraintViolation = 547;

        // ============================================================
        // NULL and data integrity errors
        // ============================================================

        /// <summary>
        /// Cannot insert NULL into a column that does not allow NULL.
        /// </summary>
        public const int CannotInsertNull = 515;

        /// <summary>
        /// String or binary data would be truncated (modern SQL Server).
        /// </summary>
        public const int StringOrBinaryDataTruncated = 2628;

        /// <summary>
        /// String or binary data would be truncated (older SQL Server).
        /// </summary>
        public const int StringOrBinaryDataTruncatedLegacy = 8152;

        // ============================================================
        // Identity errors
        // ============================================================

        /// <summary>
        /// Cannot insert explicit value into an identity column when IDENTITY_INSERT is OFF.
        /// </summary>
        public const int IdentityInsertDisabled = 544;

        /// <summary>
        /// Explicit identity value must be specified.
        /// </summary>
        public const int IdentityValueRequired = 545;

        // ============================================================
        // Transactions and locking
        // ============================================================

        /// <summary>
        /// Transaction deadlock victim.
        /// </summary>
        public const int DeadlockVictim = 1205;

        /// <summary>
        /// Lock request timeout period exceeded.
        /// </summary>
        public const int LockRequestTimeout = 1222;

        /// <summary>
        /// SQL Server cannot obtain the required lock resources.
        /// </summary>
        public const int InsufficientLockResources = 1204;

        // ============================================================
        // Database and connection errors
        // ============================================================

        /// <summary>
        /// Cannot open the requested database.
        /// </summary>
        public const int CannotOpenDatabase = 4060;

        /// <summary>
        /// Login failed for the user.
        /// </summary>
        public const int LoginFailed = 18456;

        /// <summary>
        /// Database is currently unavailable.
        /// </summary>
        public const int DatabaseUnavailable = 40613;

        // ============================================================
        // Query and object errors
        // ============================================================

        /// <summary>
        /// Invalid object name (table, view, etc.).
        /// </summary>
        public const int InvalidObjectName = 208;

        /// <summary>
        /// Invalid column name.
        /// </summary>
        public const int InvalidColumnName = 207;

        /// <summary>
        /// Permission denied.
        /// </summary>
        public const int PermissionDenied = 229;

        // ============================================================
        // SqlClient errors (not SQL Server Engine message numbers)
        // ============================================================

        /// <summary>
        /// SQL command timeout (SqlClient).
        /// </summary>
        public const int CommandTimeout = -2;
    }
}
