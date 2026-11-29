namespace BlackwaterSoftware.Common.Exceptions
{
    /// <summary>
    /// Represents one or more validation failures.
    /// </summary>
    public class ValidationException : Exception
    {
        /// <summary>
        /// Gets the collection of validation errors.
        /// The key represents the field or property name.
        /// The value contains one or more validation messages.
        /// </summary>
        public IReadOnlyDictionary<string, IReadOnlyList<string>> Errors { get; }

        /// <summary>
        /// Gets the unique validation error code.
        /// </summary>
        public string? ErrorCode { get; }

        /// <summary>
        /// Initializes a new instance of the ValidationException class.
        /// </summary>
        public ValidationException() : this("One or more validation errors occurred.") { }

        /// <summary>
        /// Initializes a new instance with a specified message.
        /// </summary>
        public ValidationException(string message) : this(message, null, null) { }

        /// <summary>
        /// Initializes a new instance with validation errors.
        /// </summary>
        public ValidationException(IDictionary<string, string[]> errors)
            : this(
                "One or more validation errors occurred.",
                null,
                errors) { }

        /// <summary>
        /// Initializes a new instance with a message and validation errors.
        /// </summary>
        public ValidationException(string message, IDictionary<string, string[]> errors) : this(message, null, errors) { }

        /// <summary>
        /// Initializes a new instance with a message, error code
        /// and validation errors.
        /// </summary>
        public ValidationException(
            string message,
            string? errorCode,
            IDictionary<string, string[]>? errors)
            : base(message)
        {
            ErrorCode = errorCode;

            Errors = errors is null
                ? new Dictionary<string, IReadOnlyList<string>>()
                : errors.ToDictionary(
                    item => item.Key,
                    item => (IReadOnlyList<string>)Array.AsReadOnly(
                        item.Value.ToArray()));
        }
    }
}
