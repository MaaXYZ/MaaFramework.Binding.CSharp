using MaaFramework.Binding.Abstractions;
using System.Runtime.InteropServices;
using static MaaFramework.Binding.Interop.Native.MaaToolkit;

namespace MaaFramework.Binding;

/// <inheritdoc cref="IMaaPortalHelper"/>
public sealed class MaaPortalHelper : MaaDisposableHandle<nint>, IMaaPortalHelper
{
    /// <summary>Creates a desktop portal screen capture session.</summary>
    public MaaPortalHelper() : base(0)
    {
        var handle = MaaToolkitPortalHelperCreate();
        MaaInteroperationException.ThrowIf(handle == 0);
        SetHandle(handle, needReleased: true);
        ThrowOnInvalid = true;
    }

    /// <inheritdoc/>
    public bool OpenStream() => MaaToolkitPortalHelperOpenStream(Handle);

    /// <inheritdoc/>
    public bool Persist
    {
        get => MaaToolkitPortalHelperGetPersist(Handle);
        set => MaaToolkitPortalHelperSetPersist(Handle, value);
    }

    /// <inheritdoc/>
    public string? RestoreToken
    {
        get => Marshal.PtrToStringUTF8(MaaToolkitPortalHelperGetRestoreToken(Handle));
        set => MaaToolkitPortalHelperSetRestoreToken(Handle, value ?? string.Empty);
    }

    /// <inheritdoc/>
    public int TakePipeWireFileDescriptor() => MaaToolkitPortalHelperGetPipeWireFD(Handle);

    /// <inheritdoc/>
    public uint PipeWireNodeId => MaaToolkitPortalHelperGetPipeWireNodeID(Handle);

    /// <inheritdoc/>
    protected override void ReleaseHandle(nint handle) => MaaToolkitPortalHelperDestroy(handle);
}
