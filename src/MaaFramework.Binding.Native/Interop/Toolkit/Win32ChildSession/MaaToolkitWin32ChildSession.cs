#pragma warning disable CA1401, S4200 // The low-level interop API intentionally exposes the native entry points.

using System.Runtime.InteropServices;

namespace MaaFramework.Binding.Interop.Native;

public static partial class MaaToolkit
{
    /// <summary>Starts the bundled Windows Provider and writes its descriptor to the buffer.</summary>
    [LibraryImport("MaaToolkit")]
    public static partial nint MaaToolkitWin32ChildSessionStartProvider(MaaStringBufferHandle connection);

    /// <summary>Stops the Provider and disconnects its child desktop.</summary>
    [LibraryImport("MaaToolkit")]
    public static partial void MaaToolkitWin32ChildSessionDestroy(nint session);
}
