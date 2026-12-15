using MaaFramework.Binding.Interop.Native;
using static MaaFramework.Binding.Interop.Native.MaaController;

namespace MaaFramework.Binding;

/// <summary>Controls an existing HTTP(S) tab or owns a separately launched browser.</summary>
public class MaaBrowserController : MaaController
{
    /// <summary>Creates a browser controller. Only Launch closes the browser on disposal.</summary>
    /// <param name="targetId">The ID from FindBrowserPages, or an empty string for Launch.</param>
    /// <param name="connection">Use the same connection as discovery for Attach or Endpoint.</param>
    /// <param name="inputMethod">Mouse or touch input.</param>
    /// <param name="link">Whether to connect on construction.</param>
    /// <param name="check">Whether to throw if the initial connection fails.</param>
    public MaaBrowserController(string targetId, BrowserConnection connection, BrowserInputMethod inputMethod = BrowserInputMethod.Mouse,
        LinkOption link = LinkOption.Start, CheckStatusOption check = CheckStatusOption.ThrowIfNotSucceeded)
        : base(BrowserConnectionNative.Invoke(connection, native => MaaBrowserControllerCreate(targetId.RequireNoEmbeddedNul(nameof(targetId)), native, inputMethod)),
            link, check, "Browser")
    {
    }
}
