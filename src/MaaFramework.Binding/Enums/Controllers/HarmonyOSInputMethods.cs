namespace MaaFramework.Binding;

#pragma warning disable CA1028 // Matches the native uint64_t mask.

/// <summary>Available HarmonyOS HDC input methods.</summary>
[Flags]
public enum HarmonyOSInputMethods : ulong
{
    /// <summary>No input method.</summary>
    None = 0,
    /// <summary>Use HDC shell for click, swipe, key clicks, and text. Independent touch or key down/up is unsupported.</summary>
    HdcShell = 1,
    /// <summary>All supported input methods.</summary>
    All = HdcShell,
    /// <summary>The default HDC shell input method.</summary>
    Default = HdcShell,
}
