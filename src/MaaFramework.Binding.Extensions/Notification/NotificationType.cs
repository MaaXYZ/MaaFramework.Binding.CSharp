namespace MaaFramework.Binding.Notification;

/// <summary>
///     Notification type.
/// </summary>
public enum NotificationType
{
    /// <summary>
    ///     Unknown notification.
    /// </summary>
    Unknown = 0,

    /// <summary>
    ///     Starting notification.
    /// </summary>
    Starting = 1,

    /// <summary>
    ///     Succeeded notification.
    /// </summary>
    Succeeded = 2,

    /// <summary>
    ///     Failed notification.
    /// </summary>
    Failed = 3,

    /// <summary>A stop request cancelled this operation.</summary>
    Cancelled = 4,

    /// <summary>The scheduler moved between nodes.</summary>
    Transition = 5,
}
