namespace MaaFramework.Binding;

#pragma warning disable CS1591
#pragma warning disable CA1027, CA1028 // The native ABI requires a single uint64_t method.

/// <summary>The Linux input backend.</summary>
public enum LinuxInputMethod : ulong
{
    None = 0,
    Wlr = 1,
    UInput = 2,
    Libei = 4,
}
