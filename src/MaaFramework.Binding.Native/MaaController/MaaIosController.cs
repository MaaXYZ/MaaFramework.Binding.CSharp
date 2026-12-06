using System.Diagnostics.CodeAnalysis;
using static MaaFramework.Binding.Interop.Native.MaaController;

namespace MaaFramework.Binding;

/// <summary>Creates an iOS controller for the specified device and connection method.</summary>
public class MaaIosController : MaaController
{
    /// <inheritdoc cref="MaaIosController"/>
    public MaaIosController(string udid, IosScreencapMethods screencapMethods = IosScreencapMethods.Default, IosConnectionMethod connectionMethod = IosConnectionMethod.Auto, [StringSyntax("Json")] string configJson = "{}", LinkOption link = LinkOption.Start, CheckStatusOption check = CheckStatusOption.ThrowIfNotSucceeded)
        : base(MaaIOSControllerCreate(udid, screencapMethods, connectionMethod, configJson), link, check, udid)
    {
    }
}
