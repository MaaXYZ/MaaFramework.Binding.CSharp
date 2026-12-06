using System.Diagnostics.CodeAnalysis;
using static MaaFramework.Binding.Interop.Native.MaaController;

namespace MaaFramework.Binding;

/// <summary>Creates a Linux controller using the screencap, input and backend settings in the JSON configuration.</summary>
public class MaaLinuxController : MaaController
{
    /// <inheritdoc cref="MaaLinuxController"/>
    public MaaLinuxController([StringSyntax("Json")] string configJson, LinkOption link = LinkOption.Start, CheckStatusOption check = CheckStatusOption.ThrowIfNotSucceeded)
        : base(MaaLinuxControllerCreate(configJson), link, check, configJson)
    {
    }
}
