using System.Diagnostics.CodeAnalysis;
using static MaaFramework.Binding.Interop.Native.MaaController;

namespace MaaFramework.Binding;

/// <summary>Loads a custom controller factory from a native library using the supplied JSON configuration.</summary>
public class MaaLibraryController : MaaController
{
    /// <inheritdoc cref="MaaLibraryController"/>
    public MaaLibraryController(string libraryPath, [StringSyntax("Json")] string configJson = "{}", LinkOption link = LinkOption.Start, CheckStatusOption check = CheckStatusOption.ThrowIfNotSucceeded)
        : base(MaaCustomControllerCreateFromLibrary(libraryPath, configJson), link, check, libraryPath)
    {
    }
}
