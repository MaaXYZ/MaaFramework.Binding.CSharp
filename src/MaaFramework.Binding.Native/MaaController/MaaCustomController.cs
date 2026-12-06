using MaaFramework.Binding.Custom;
using MaaFramework.Binding.Interop.Native;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using static MaaFramework.Binding.Interop.Native.MaaController;

namespace MaaFramework.Binding;

/// <summary>
///     A wrapper class providing a reference implementation for <see cref="MaaCustomControllerCreateV2"/>.
/// </summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class MaaCustomController : MaaController
{
    [ExcludeFromCodeCoverage(Justification = "Debugger display.")]
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => IsInvalid
        ? $"Invalid {GetType().Name}"
        : $"{GetType().Name} {{ {nameof(_api.Name)} = {_api.Name} }}";

    private readonly IMaaCustomController _api;
    private int _released;

    /// <summary>
    ///     Creates a <see cref="MaaCustomController"/> instance.
    /// </summary>
    /// <param name="api">The <see cref="IMaaCustomController"/>.</param>
    /// <param name="link">Executes <see cref="IMaaController.LinkStart"/> if <see cref="LinkOption.Start"/>; otherwise, not link.</param>
    /// <param name="check">Checks LinkStart().Wait() status if <see cref="CheckStatusOption.ThrowIfNotSucceeded"/>; otherwise, not check.</param>
    /// <remarks>
    ///     Wrapper of <see cref="MaaCustomControllerCreateV2"/>.
    /// </remarks>
    /// <exception cref="ArgumentException"/>
    /// <exception cref="MaaJobStatusException"/>
    public MaaCustomController(IMaaCustomController api, LinkOption link = LinkOption.Start, CheckStatusOption check = CheckStatusOption.ThrowIfNotSucceeded)
    {
        ArgumentNullException.ThrowIfNull(api);

        _api = api;
        var handle = MaaCustomControllerCreateV2(_api, nint.Zero, MaaCustomControllerMarshaller.AbiVersion, MaaCustomControllerMarshaller.TableSize);
        SetHandle(handle, needReleased: true);
        try
        {
            MaaInteroperationException.ThrowIf(handle == 0, "Failed to create a custom controller.");
            _ = MaaControllerAddSink(handle, MaaEventCallback, (nint)MaaHandleType.Controller);
            if (link == LinkOption.Start)
                LinkStartOnConstructed(check, "", api.Name);
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _released, 1) != 0)
            return;

        try
        {
            base.Dispose(disposing);
        }
        finally
        {
            if (MaaCustomControllerMarshaller.ManagedToUnmanagedIn.Release(_api))
                _api.Dispose();
        }
    }
}
