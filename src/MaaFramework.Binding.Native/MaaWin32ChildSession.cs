using MaaFramework.Binding.Abstractions;
using MaaFramework.Binding.Buffers;
using System.Diagnostics;
using static MaaFramework.Binding.Interop.Native.MaaToolkit;

namespace MaaFramework.Binding;

/// <inheritdoc cref="IMaaWin32ChildSession"/>
public sealed class MaaWin32ChildSession : MaaDisposableHandle<nint>, IMaaWin32ChildSession
{
    /// <summary>Starts the bundled Provider. Run on a worker thread to allow Windows sign-in.</summary>
    public MaaWin32ChildSession() : base(0)
    {
        using var buffer = new MaaStringBuffer();
        var handle = MaaToolkitWin32ChildSessionStartProvider(buffer.Handle);
        MaaInteroperationException.ThrowIf(handle == 0, "Failed to start the Windows child session Provider.");
        try
        {
            Connection = buffer.ToString();
            MaaInteroperationException.ThrowIf(string.IsNullOrEmpty(Connection), "The Windows child session Provider returned no connection descriptor.");
            SetHandle(handle, needReleased: true);
        }
        catch
        {
            MaaToolkitWin32ChildSessionDestroy(handle);
            throw;
        }
    }

    /// <inheritdoc/>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string Connection { get; }

    /// <inheritdoc/>
    protected override void ReleaseHandle(nint handle) => MaaToolkitWin32ChildSessionDestroy(handle);
}
