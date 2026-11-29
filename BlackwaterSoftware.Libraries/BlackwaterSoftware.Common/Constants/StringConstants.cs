namespace BlackwaterSoftware.Common.Constants
{
    /// <summary>
    /// Common reusable string constants for consistent application development.
    /// </summary>
    public static class StringConstants
    {
        // ============================================================
        // WHITESPACE
        // ============================================================

        public const string Empty = "";
        public const string Space = " ";
        public const string Tab = "\t";
        public const string NewLine = "\n";
        public const string WindowsNewLine = "\r\n";
        public const string CarriageReturn = "\r";

        // ============================================================
        // COMMON SEPARATORS
        // ============================================================

        public const string Comma = ",";
        public const string Semicolon = ";";
        public const string Colon = ":";
        public const string Dash = "-";
        public const string Underscore = "_";
        public const string Period = ".";
        public const string ForwardSlash = "/";
        public const string BackSlash = "\\";
        public const string Pipe = "|";
        public const string At = "@";
        public const string Hash = "#";
        public const string Ampersand = "&";
        public const string Plus = "+";
        public const string Equals = "=";
        public const string QuestionMark = "?";

        // ============================================================
        // BRACKETS
        // ============================================================

        public const string OpenParenthesis = "(";
        public const string CloseParenthesis = ")";
        public const string OpenSquareBracket = "[";
        public const string CloseSquareBracket = "]";
        public const string OpenCurlyBracket = "{";
        public const string CloseCurlyBracket = "}";

        // ============================================================
        // COMMON TEXT VALUES
        // ============================================================

        public const string True = "true";
        public const string False = "false";
        public const string Yes = "Yes";
        public const string No = "No";
        public const string On = "On";
        public const string Off = "Off";
        public const string Null = "null";
        public const string Undefined = "undefined";
        public const string Unknown = "Unknown";
        public const string None = "None";
        public const string NotApplicable = "N/A";
        public const string NotAvailable = "Not Available";

        // ============================================================
        // FILE EXTENSIONS
        // ============================================================

        public const string JsonExtension = ".json";
        public const string XmlExtension = ".xml";
        public const string CsvExtension = ".csv";
        public const string TxtExtension = ".txt";
        public const string PdfExtension = ".pdf";
        public const string ZipExtension = ".zip";
        public const string LogExtension = ".log";
        public const string HtmlExtension = ".html";
        public const string CssExtension = ".css";
        public const string JavaScriptExtension = ".js";
        public const string SqlExtension = ".sql";
        public const string ExcelExtension = ".xlsx";
        public const string WordExtension = ".docx";

        // ============================================================
        // MIME TYPES
        // ============================================================

        public const string JsonMimeType = "application/json";
        public const string XmlMimeType = "application/xml";
        public const string CsvMimeType = "text/csv";
        public const string PlainTextMimeType = "text/plain";
        public const string HtmlMimeType = "text/html";
        public const string PdfMimeType = "application/pdf";
        public const string ZipMimeType = "application/zip";
        public const string OctetStreamMimeType = "application/octet-stream";
        public const string FormUrlEncodedMimeType = "application/x-www-form-urlencoded";
        public const string MultipartFormDataMimeType = "multipart/form-data";

        // ============================================================
        // COMMON HTTP HEADER NAMES
        // ============================================================

        public const string AuthorizationHeader = "Authorization";
        public const string ContentTypeHeader = "Content-Type";
        public const string AcceptHeader = "Accept";
        public const string UserAgentHeader = "User-Agent";
        public const string CorrelationIdHeader = "X-Correlation-ID";
        public const string RequestIdHeader = "X-Request-ID";

        // ============================================================
        // COMMON AUTHENTICATION VALUES
        // ============================================================

        public const string Bearer = "Bearer";
        public const string Basic = "Basic";
        public const string ApiKey = "ApiKey";

        // ============================================================
        // COMMON DATABASE VALUES
        // ============================================================

        public const string DefaultSchema = "dbo";
        public const string SqlNull = "NULL";
        public const string SqlWildcard = "%";
        public const string SqlParameterPrefix = "@";

        // ============================================================
        // COMMON REGEX PATTERNS
        // ============================================================

        public const string DigitsOnlyPattern = @"^\d+$";
        public const string LettersOnlyPattern = @"^[a-zA-Z]+$";
        public const string AlphaNumericPattern = @"^[a-zA-Z0-9]+$";
        public const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        // ============================================================
        // COMMON URL VALUES
        // ============================================================

        public const string HttpPrefix = "http://";
        public const string HttpsPrefix = "https://";
        public const string WwwPrefix = "www.";

        // ============================================================
        // COMMON LOGGING VALUES
        // ============================================================

        public const string LogSeparator = " | ";
        public const string LogError = "ERROR";
        public const string LogWarning = "WARNING";
        public const string LogInformation = "INFORMATION";
        public const string LogDebug = "DEBUG";

        // ============================================================
        // COMMON PLACEHOLDERS
        // ============================================================

        public const string Placeholder = "{0}";
        public const string Placeholder1 = "{1}";
        public const string Placeholder2 = "{2}";
        public const string Placeholder3 = "{3}";
    }
}
