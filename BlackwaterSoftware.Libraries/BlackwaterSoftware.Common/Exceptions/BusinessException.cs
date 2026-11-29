namespace BlackwaterSoftware.Common.Exceptions
{
    /// <summary>
    /// Represents an exception caused by a business rule violation.
    /// </summary>
    public class BusinessException : Exception
    {
        /// <summary>
        /// Gets the unique business error code.
        /// </summary>
        public string? ErrorCode { get; }

        /// <summary>
        /// Gets additional contextual information about the exception.
        /// </summary>
        public IReadOnlyDictionary<string, object?> Context { get; }

        /// <summary>
        /// Initializes a new instance of the BusinessException class.
        /// </summary>
        public BusinessException() : this("A business rule violation occurred.") { }

        /// <summary>
        /// Initializes a new instance with a specified message.
        /// </summary>
        public BusinessException(string message) : this(message, null, null, null) { }

        /// <summary>
        /// Initializes a new instance with a message and error code.
        /// </summary>
        public BusinessException(string message, string errorCode) : this(message, errorCode, null, null) { }

        /// <summary>
        /// Initializes a new instance with a message and inner exception.
        /// </summary>
        public BusinessException(string message, Exception innerException) : this(message, null, innerException, null) { }

        /// <summary>
        /// Initializes a new instance with a message, error code,
        /// inner exception and contextual information.
        /// </summary>
        public BusinessException(
            string message,
            string? errorCode,
            Exception? innerException,
            IDictionary<string, object?>? context)
            : base(message, innerException)
        {
            ErrorCode = errorCode;

            Context = context is null
                ? new Dictionary<string, object?>()
                : new Dictionary<string, object?>(context);
        }
    }
}
