namespace BlackwaterSoftware.Common.Enums
{
    /// <summary>
    /// Represents common application and workflow statuses.
    /// </summary>
    public enum ApplicationStatus
    {
        /// <summary>
        /// No status has been assigned.
        /// </summary>
        Unknown = 0,

        /// <summary>
        /// Item has been created but not yet processed.
        /// </summary>
        Pending = 1,

        /// <summary>
        /// Item is currently being processed.
        /// </summary>
        InProgress = 2,

        /// <summary>
        /// Item is active and available for use.
        /// </summary>
        Active = 3,

        /// <summary>
        /// Item has been temporarily disabled.
        /// </summary>
        Inactive = 4,

        /// <summary>
        /// Item has been successfully completed.
        /// </summary>
        Completed = 5,

        /// <summary>
        /// Processing or operation has failed.
        /// </summary>
        Failed = 6,

        /// <summary>
        /// Item has been cancelled.
        /// </summary>
        Cancelled = 7,

        /// <summary>
        /// Item has been rejected.
        /// </summary>
        Rejected = 8,

        /// <summary>
        /// Item has been approved.
        /// </summary>
        Approved = 9,

        /// <summary>
        /// Item is awaiting approval.
        /// </summary>
        AwaitingApproval = 10,

        /// <summary>
        /// Item has been suspended.
        /// </summary>
        Suspended = 11,

        /// <summary>
        /// Item has been placed on hold.
        /// </summary>
        OnHold = 12,

        /// <summary>
        /// Item has been archived.
        /// </summary>
        Archived = 13,

        /// <summary>
        /// Item has expired.
        /// </summary>
        Expired = 14,

        /// <summary>
        /// Item has been deleted or marked for deletion.
        /// </summary>
        Deleted = 15
    }
}
