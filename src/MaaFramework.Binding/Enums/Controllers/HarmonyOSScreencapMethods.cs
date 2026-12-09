namespace MaaFramework.Binding;

#pragma warning disable CA1028 // Matches the native uint64_t mask.

/// <summary>Available HarmonyOS HDC screencap methods.</summary>
[Flags]
public enum HarmonyOSScreencapMethods : ulong
{
    /// <summary>No screenshot method.</summary>
    None = 0,
    /// <summary>Capture with snapshot_display and retrieve the file via HDC. Tried first when both methods are enabled.</summary>
    SnapshotDisplayAndRecv = 1,
    /// <summary>Capture with screencap. Used as a per-capture fallback when both methods are enabled.</summary>
    ScreenCap = 2,
    /// <summary>All supported screenshot methods.</summary>
    All = SnapshotDisplayAndRecv | ScreenCap,
    /// <summary>Try both screenshot methods.</summary>
    Default = All,
}
