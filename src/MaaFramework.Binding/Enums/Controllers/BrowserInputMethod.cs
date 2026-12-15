namespace MaaFramework.Binding;

#pragma warning disable CA1028 // Native MaaBrowserInputMethod is uint64_t.

/// <summary>Input method for a browser controller.</summary>
public enum BrowserInputMethod : ulong
{
    /// <summary>No input method. Select Mouse or Touch when creating a controller.</summary>
    None = 0,
    /// <summary>Mouse events.</summary>
    Mouse = 1,
    /// <summary>Touch events.</summary>
    Touch = 2,
}
