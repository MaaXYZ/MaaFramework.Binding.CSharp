using static MaaFramework.Binding.Interop.Native.MaaController;

namespace MaaFramework.Binding;

/// <summary>Creates a KWin controller for the specified device node and screen dimensions.</summary>
public class MaaKWinController : MaaController
{
    /// <inheritdoc cref="MaaKWinController"/>
    public MaaKWinController(string deviceNode, int screenWidth, int screenHeight, bool useWin32VirtualKeyCodes = false, LinkOption link = LinkOption.Start, CheckStatusOption check = CheckStatusOption.ThrowIfNotSucceeded)
        : base(MaaKWinControllerCreate(deviceNode, screenWidth, screenHeight, useWin32VirtualKeyCodes), link, check, deviceNode)
    {
    }
}
