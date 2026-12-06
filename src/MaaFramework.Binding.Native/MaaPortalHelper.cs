using MaaFramework.Binding.Abstractions;
using System.Runtime.InteropServices;
using static MaaFramework.Binding.Interop.Native.MaaToolkit;

namespace MaaFramework.Binding;

/// <inheritdoc cref="IMaaPortalHelper"/>
public sealed class MaaPortalHelper : MaaDisposableHandle<nint>, IMaaPortalHelper
{
    private readonly object _sessionLock = new();
    private bool _transferred;

    /// <summary>Creates a desktop portal screen capture session.</summary>
    public MaaPortalHelper() : base(0)
    {
        var handle = MaaToolkitPortalHelperCreate();
        MaaInteroperationException.ThrowIf(handle == 0);
        SetHandle(handle, needReleased: true);
        ThrowOnInvalid = true;
    }

    /// <inheritdoc/>
    public bool OpenStream()
    {
        lock (_sessionLock)
            return !_transferred && MaaToolkitPortalHelperOpenStream(Handle);
    }

    /// <inheritdoc/>
    public bool Persist
    {
        get { lock (_sessionLock) return MaaToolkitPortalHelperGetPersist(Handle); }
        set { lock (_sessionLock) MaaToolkitPortalHelperSetPersist(Handle, value); }
    }

    /// <inheritdoc/>
    public string? RestoreToken
    {
        get { lock (_sessionLock) return Marshal.PtrToStringUTF8(MaaToolkitPortalHelperGetRestoreToken(Handle)); }
        set { lock (_sessionLock) MaaToolkitPortalHelperSetRestoreToken(Handle, value ?? string.Empty); }
    }

    /// <inheritdoc/>
    public int TakePipeWireFileDescriptor()
    {
        lock (_sessionLock)
        {
            if (_transferred)
                return -1;

            var descriptor = MaaToolkitPortalHelperGetPipeWireFD(Handle);
            _transferred = descriptor >= 0;
            return descriptor;
        }
    }

    /// <inheritdoc/>
    public uint PipeWireNodeId
    {
        get { lock (_sessionLock) return MaaToolkitPortalHelperGetPipeWireNodeID(Handle); }
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        lock (_sessionLock)
            base.Dispose(disposing);
    }

    /// <inheritdoc/>
    protected override void ReleaseHandle(nint handle) => MaaToolkitPortalHelperDestroy(handle);
}
