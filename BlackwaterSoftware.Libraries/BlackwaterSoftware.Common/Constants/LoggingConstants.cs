namespace BlackwaterSoftware.Common.Constants
{
    /// <summary>
    /// Common logging constants used across applications.
    /// </summary>
    public static class LoggingConstants
    {
        // ============================================================
        // LOG MESSAGE TEMPLATES
        // ============================================================

        public const string ApplicationStarted = "Application {ApplicationName} started.";
        public const string ApplicationStopping = "Application {ApplicationName} is stopping.";
        public const string ApplicationStopped = "Application {ApplicationName} stopped.";
        public const string OperationStarted = "Operation {OperationName} started.";
        public const string OperationCompleted = "Operation {OperationName} completed.";
        public const string OperationFailed = "Operation {OperationName} failed.";
        public const string UnhandledException = "An unhandled exception occurred.";
        public const string ValidationFailed = "Validation failed for {EntityName}.";
        public const string DatabaseOperationFailed = "Database operation {OperationName} failed.";
        public const string ExternalServiceFailed = "External service {ServiceName} returned an error.";

        // ============================================================
        // COMMON LOGGING PROPERTY NAMES
        // ============================================================

        public const string ApplicationName = "ApplicationName";
        public const string Environment = "Environment";
        public const string MachineName = "MachineName";
        public const string UserId = "UserId";
        public const string CorrelationId = "CorrelationId";
        public const string RequestId = "RequestId";
        public const string OperationName = "OperationName";
        public const string Duration = "Duration";
        public const string Exception = "Exception";
        public const string StatusCode = "StatusCode";

        // ============================================================
        // LOGGING SCOPES
        // ============================================================

        public const string HttpRequestScope = "HttpRequest";
        public const string DatabaseScope = "Database";
        public const string AuthenticationScope = "Authentication";
        public const string AuthorizationScope = "Authorization";
        public const string BackgroundJobScope = "BackgroundJob";
        public const string ExternalServiceScope = "ExternalService";

        // ============================================================
        // COMMON LOGGING CATEGORIES
        // ============================================================

        public const string ApplicationCategory = "Application";
        public const string DatabaseCategory = "Database";
        public const string SecurityCategory = "Security";
        public const string PerformanceCategory = "Performance";
        public const string IntegrationCategory = "Integration";
        public const string AuditCategory = "Audit";

        // ============================================================
        // PERFORMANCE LOGGING
        // ============================================================

        public const string PerformanceWarning = "Operation {OperationName} took longer than expected.";
        public const string SlowDatabaseQuery = "Database query took {Duration} milliseconds.";
        public const string SlowHttpRequest = "HTTP request {RequestPath} took {Duration} milliseconds.";
    }
}
