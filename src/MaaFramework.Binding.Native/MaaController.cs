using MaaFramework.Binding.Abstractions;
using MaaFramework.Binding.Buffers;
using MaaFramework.Binding.Interop.Native;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using static MaaFramework.Binding.Interop.Native.MaaController;

namespace MaaFramework.Binding;

/// <summary>
///     A wrapper class providing a reference implementation for <see cref="MaaFramework.Binding.Interop.Native.MaaController"/>.
/// </summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class MaaController : MaaCommon, IMaaController<MaaControllerHandle>, IMaaPost
{
    [ExcludeFromCodeCoverage(Justification = "Debugger display.")]
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => IsInvalid
        ? $"Invalid {GetType().Name}"
        : $"{GetType().Name} {{ }}";

    internal sealed class NullController : MaaController { internal NullController() : base(MaaControllerHandle.Zero) { } }

    /// <summary>
    ///     Represents a null instance of the <see cref="MaaController"/> type.
    /// </summary>
    public static MaaController Null { get; } = new NullController();

    [ExcludeFromCodeCoverage(Justification = "Test for stateful mode.")]
    internal MaaController(MaaControllerHandle handle)
    {
        SetHandle(handle, needReleased: false);
    }

    /// <summary>
    ///     Creates a <see cref="MaaController"/> instance.
    /// </summary>
    protected MaaController()
    {
    }

    internal MaaController(MaaControllerHandle handle, LinkOption link, CheckStatusOption check, string target)
    {
        try
        {
            InitializeController(handle, link, check, target);
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    internal void InitializeController(MaaControllerHandle handle, LinkOption link, CheckStatusOption check, string target)
    {
        MaaInteroperationException.ThrowIf(handle == 0, $"Failed to create controller for '{target}'.");
        SetHandle(handle, needReleased: true);
        var sinkId = MaaControllerAddSink(handle, MaaEventCallback, (nint)MaaHandleType.Controller);
        MaaInteroperationException.ThrowIf(sinkId == MaaDef.MaaInvalidId, "Failed to register the controller notification sink.");
        if (link == LinkOption.Start)
            LinkStartOnConstructed(check, target);
    }

    /// <summary>
    ///     Connects the address specified by the constructor on constructed.
    /// </summary>
    /// <param name="check">Checks LinkStart().Wait() status if <see cref="CheckStatusOption.ThrowIfNotSucceeded"/>; otherwise, not check.</param>
    /// <param name="args">The key arguments.</param>
    /// <exception cref="MaaJobStatusException"/>
    protected void LinkStartOnConstructed(CheckStatusOption check, params object?[] args)
    {
        var status = LinkStart().Wait();
        if (check == CheckStatusOption.ThrowIfNotSucceeded)
            _ = status.ThrowIfNot(MaaJobStatus.Succeeded, MaaJobStatusException.MaaControllerMessage, args);
    }

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerDestroy"/>.
    /// </remarks>
    protected override void ReleaseHandle(MaaControllerHandle handle)
    {
        try
        {
            if (LastJob != null)
                _ = MaaControllerWait(handle, LastJob.Id);
        }
        finally
        {
            MaaControllerDestroy(handle);
        }
    }

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerSetOption"/>.
    /// </remarks>
    public bool SetOption<T>(ControllerOption opt, T value)
    {
        ArgumentNullException.ThrowIfNull(value);

        var optValue = (value, opt) switch
        {
            (int vvvv, ControllerOption.ScreenshotTargetLongSide
                    or ControllerOption.ScreenshotTargetShortSide
                    or ControllerOption.ScreenshotResizeMethod) => vvvv.ToMaaOptionValue(),
            (bool vvv, ControllerOption.ScreenshotUseRawSize
                    or ControllerOption.MouseLockFollow) => vvv.ToMaaOptionValue(),

            (IEnumerable<int> ints, ControllerOption.BackgroundManagedKeys or ControllerOption.ScreenshotTargetExpand) => ints.ToMaaOptionValue(),

            _ => throw new NotSupportedException($"'{nameof(ControllerOption)}.{opt}' or type '{typeof(T)}' is not supported."),
        };

        return MaaControllerSetOption(Handle, (MaaCtrlOption)opt, optValue, (MaaOptionValueSize)optValue.Length);
    }

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostConnection"/>.
    /// </remarks>
    public MaaJob LinkStart()
        => CreateJob(MaaControllerPostConnection(Handle));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostClickV2"/>.
    /// </remarks>
    public MaaJob Click(int x, int y, int contact = 0, int pressure = 1)
        => CreateJob(MaaControllerPostClickV2(Handle, x, y, contact, pressure));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostSwipeV2"/>.
    /// </remarks>
    public MaaJob Swipe(int x1, int y1, int x2, int y2, int duration, int contact = 0, int pressure = 1)
        => CreateJob(MaaControllerPostSwipeV2(Handle, x1, y1, x2, y2, duration, contact, pressure));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostPressKey"/>.
    /// </remarks>
    [Obsolete($"Use {nameof(ClickKey)}() instead.")]
    public MaaJob PressKey(int keyCode)
        => CreateJob(MaaControllerPostPressKey(Handle, keyCode));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostClickKey"/>.
    /// </remarks>
    public MaaJob ClickKey(int keyCode)
        => CreateJob(MaaControllerPostClickKey(Handle, keyCode));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostInputText"/>.
    /// </remarks>
    public MaaJob InputText(string text)
        => CreateJob(MaaControllerPostInputText(Handle, text));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostStartApp"/>.
    /// </remarks>
    public MaaJob StartApp(string intent)
        => CreateJob(MaaControllerPostStartApp(Handle, intent.RequireNoEmbeddedNul(nameof(intent))));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostStopApp"/>.
    /// </remarks>
    public MaaJob StopApp(string intent)
        => CreateJob(MaaControllerPostStopApp(Handle, intent.RequireNoEmbeddedNul(nameof(intent))));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostTouchDown"/>.
    /// </remarks>
    public MaaJob TouchDown(int contact, int x, int y, int pressure = 1)
        => CreateJob(MaaControllerPostTouchDown(Handle, contact, x, y, pressure));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostTouchMove"/>.
    /// </remarks>
    public MaaJob TouchMove(int contact, int x, int y, int pressure = 1)
        => CreateJob(MaaControllerPostTouchMove(Handle, contact, x, y, pressure));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostTouchUp"/>.
    /// </remarks>
    public MaaJob TouchUp(int contact)
        => CreateJob(MaaControllerPostTouchUp(Handle, contact));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostRelativeMove"/>.
    /// </remarks>
    public MaaJob RelativeMove(int dx, int dy)
        => CreateJob(MaaControllerPostRelativeMove(Handle, dx, dy));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostKeyDown"/>.
    /// </remarks>
    public MaaJob KeyDown(int keyCode)
        => CreateJob(MaaControllerPostKeyDown(Handle, keyCode));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostKeyUp"/>.
    /// </remarks>
    public MaaJob KeyUp(int keyCode)
        => CreateJob(MaaControllerPostKeyUp(Handle, keyCode));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostScreencap"/>.
    /// </remarks>
    public MaaJob Screencap()
        => CreateJob(MaaControllerPostScreencap(Handle));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostScroll"/>.
    /// </remarks>
    public MaaJob Scroll(int dx, int dy)
        => CreateJob(MaaControllerPostScroll(Handle, dx, dy));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostInactive"/>.
    /// </remarks>
    public MaaJob Inactive()
        => CreateJob(MaaControllerPostInactive(Handle));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerPostShell"/>.
    /// </remarks>
    public MaaJob Shell(string cmd, long millisecondsTimeout = 20000)
        => CreateJob(MaaControllerPostShell(Handle, cmd, millisecondsTimeout));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerGetShellOutput"/>.
    /// </remarks>
    public bool GetShellOutput([MaybeNullWhen(false)] out string output)
        => MaaStringBuffer.TryGetValue(out output, h => MaaControllerGetShellOutput(Handle, h));

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerStatus"/>.
    /// </remarks>
    [Obsolete("Deprecated from v4.5.0.")]
    public MaaJobStatus GetStatus(MaaJob job)
    {
        ArgumentNullException.ThrowIfNull(job);

        return (MaaJobStatus)MaaControllerStatus(Handle, job.Id);
    }

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerWait"/>.
    /// </remarks>
    [Obsolete("Deprecated from v4.5.0.")]
    public MaaJobStatus Wait(MaaJob job)
    {
        ArgumentNullException.ThrowIfNull(job);

        return (MaaJobStatus)MaaControllerWait(Handle, job.Id);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private MaaJob CreateJob(MaaResId id)
    {
        var job = new MaaJob(id, this);
        if (id != MaaDef.MaaInvalidId)
            LastJob = job;
        return job;
    }

    /// <inheritdoc/>
    public MaaJob? LastJob { get; private set; }

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerConnected"/>.
    /// </remarks>
    public bool IsConnected
        => MaaControllerConnected(Handle);

    /// <inheritdoc/>
    public bool GetCachedImage(IMaaImageBuffer image)
        => GetCachedImage((MaaImageBuffer)image);

    /// <inheritdoc cref="IMaaController.GetCachedImage"/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerCachedImage"/>.
    /// </remarks>
    public bool GetCachedImage(MaaImageBuffer image)
    {
        ArgumentNullException.ThrowIfNull(image);

        return MaaControllerCachedImage(Handle, image.Handle);
    }

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerGetUuid"/>.
    /// </remarks>
    public string? Uuid
    {
        get
        {
            _ = MaaStringBuffer.TryGetValue(out var uuid, h => MaaControllerGetUuid(Handle, h));
            return uuid;
        }
    }

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerGetResolution"/>.
    /// </remarks>
    public bool GetResolution(out int width, out int height)
        => MaaControllerGetResolution(Handle, out width, out height);

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaControllerGetInfo"/>.
    /// </remarks>
    public string? Info
    {
        get
        {
            _ = MaaStringBuffer.TryGetValue(out var info, h => MaaControllerGetInfo(Handle, h));
            return info;
        }
    }
}
