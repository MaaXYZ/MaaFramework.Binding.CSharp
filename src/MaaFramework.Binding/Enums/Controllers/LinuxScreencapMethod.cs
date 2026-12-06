namespace MaaFramework.Binding;

#pragma warning disable CS1591
#pragma warning disable CA1027, CA1028 // The native ABI requires a single uint64_t method.

/// <summary>The Linux screen capture backend.</summary>
public enum LinuxScreencapMethod : ulong
{
    None = 0,
    Wlr = 1,
    ExtImage = 2,
    PipeWire = 4,
    Weston = 8,
}
