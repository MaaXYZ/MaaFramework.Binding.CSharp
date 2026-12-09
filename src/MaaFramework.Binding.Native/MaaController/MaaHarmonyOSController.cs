using System.Diagnostics.CodeAnalysis;
using static MaaFramework.Binding.Interop.Native.MaaController;

namespace MaaFramework.Binding;

/// <summary>Controls a HarmonyOS device using an HDC executable on the host.</summary>
public class MaaHarmonyOSController : MaaController
{
    /// <summary>Creates a HarmonyOS controller.</summary>
    /// <param name="hdcPath">Path to the host HDC executable.</param>
    /// <param name="serial">The HDC device serial. If empty, HDC must report exactly one device.</param>
    /// <param name="screencapMethods">The allowed screenshot methods.</param>
    /// <param name="inputMethods">The allowed input methods.</param>
    /// <param name="configJson">A JSON object reserved for future options.</param>
    /// <param name="agentPath">Reserved for future use. May be empty.</param>
    /// <param name="link">Whether to connect on construction.</param>
    /// <param name="check">Whether to throw if the initial connection fails.</param>
    public MaaHarmonyOSController(string hdcPath, string serial = "", HarmonyOSScreencapMethods screencapMethods = HarmonyOSScreencapMethods.Default,
        HarmonyOSInputMethods inputMethods = HarmonyOSInputMethods.Default, [StringSyntax("Json")] string configJson = "{}", string agentPath = "",
        LinkOption link = LinkOption.Start, CheckStatusOption check = CheckStatusOption.ThrowIfNotSucceeded)
        : base(MaaHarmonyOSControllerCreate(hdcPath, serial, screencapMethods, inputMethods, configJson, agentPath), link, check, serial)
    {
    }
}
