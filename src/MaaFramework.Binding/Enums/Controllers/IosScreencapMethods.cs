namespace MaaFramework.Binding;

#pragma warning disable CS1591
#pragma warning disable CA1028, CA2217, S4070 // The native uint64_t mask uses all bits for the default.

/// <summary>Screenshot transports to try when connecting to an iOS device.</summary>
[Flags]
public enum IosScreencapMethods : ulong
{
    None = 0,
    Stream = 1,
    ScreenshotService = 2,
    All = ~None,
    Default = All,
}
