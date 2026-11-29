namespace BlackwaterSoftware.Common.Exceptions
{
    /// <summary>
    /// Represents an exception raised when a requested resource cannot be found.
    /// </summary>
    public class ResourceNotFoundException : Exception
    {
        /// <summary>
        /// Gets the name or type of the resource that could not be found.
        /// </summary>
        public string ResourceName { get; }

        /// <summary>
        /// Gets the identifier of the resource that could not be found.
        /// </summary>
        public object? ResourceId { get; }

        /// <summary>
        /// Gets the unique error code.
        /// </summary>
        public string ErrorCode { get; }

        /// <summary>
        /// Initializes a new instance with a resource name.
        /// </summary>
        public ResourceNotFoundException(string resourceName) : this(resourceName, null) { }

        /// <summary>
        /// Initializes a new instance with a resource name and identifier.
        /// </summary>
        public ResourceNotFoundException(string resourceName, object? resourceId)
            : base(CreateMessage(resourceName, resourceId))
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(resourceName);

            ResourceName = resourceName;
            ResourceId = resourceId;
            ErrorCode = "RESOURCE_NOT_FOUND";
        }

        /// <summary>
        /// Initializes a new instance with a resource name,
        /// identifier and inner exception.
        /// </summary>
        public ResourceNotFoundException(string resourceName, object? resourceId, Exception innerException)
            : base(CreateMessage(resourceName, resourceId), innerException)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(resourceName);

            ArgumentNullException.ThrowIfNull(innerException);

            ResourceName = resourceName;
            ResourceId = resourceId;
            ErrorCode = "RESOURCE_NOT_FOUND";
        }

        private static string CreateMessage(string resourceName, object? resourceId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(resourceName);

            return resourceId is null
                ? $"{resourceName} was not found."
                : $"{resourceName} with identifier '{resourceId}' was not found.";
        }
    }
}
