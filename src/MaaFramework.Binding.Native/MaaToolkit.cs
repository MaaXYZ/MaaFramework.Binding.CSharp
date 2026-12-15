using MaaFramework.Binding.Buffers;
using MaaFramework.Binding.Interop.Native;
using System.Diagnostics.CodeAnalysis;
using static MaaFramework.Binding.Interop.Native.MaaToolkit;
using static MaaFramework.Binding.Interop.Native.MaaToolkitMacOS;

namespace MaaFramework.Binding;

/// <summary>
///     A wrapper class providing a reference implementation for <see cref="MaaFramework.Binding.Interop.Native.MaaToolkit"/>.
/// </summary>
public class MaaToolkit : IMaaToolkit
{
    /// <summary>
    ///    Gets the shared <see cref="MaaToolkit"/> instance.
    /// </summary>
    public static MaaToolkit Shared { get; } = new();

    /// <summary>
    ///     Creates a <see cref="MaaToolkit"/> instance.
    /// </summary>
    /// <param name="init">Whether invokes the <see cref="IMaaToolkitConfig.InitOption"/>.</param>
    /// <param name="userPath">The user path. Default is <see cref="Environment.CurrentDirectory"/>.</param>
    /// <param name="defaultJson">The default config. Default is an empty json.</param>
    public MaaToolkit(bool init = false, string userPath = nameof(Environment.CurrentDirectory), [StringSyntax("Json")] string defaultJson = "{}")
    {
        if (init)
        {
            _ = Config.InitOption(userPath, defaultJson);
        }
    }

    /// <inheritdoc/>
    public IMaaToolkitConfig Config { get; } = new ConfigClass();

    /// <inheritdoc/>
    public IMaaToolkitAdbDevice AdbDevice { get; } = new AdbDeviceClass();

    /// <inheritdoc/>
    public IMaaToolkitDesktop Desktop { get; } = new DesktopClass();

    /// <inheritdoc/>
    public IMaaToolkitMacOS MacOS { get; } = new MacOSClass();

    /// <inheritdoc cref="MaaToolkit"/>
    protected internal class ConfigClass : IMaaToolkitConfig
    {
        /// <inheritdoc/>
        /// <remarks>
        ///     Wrapper of <see cref="MaaToolkitConfigInitOption"/>.
        /// </remarks>
        public bool InitOption(string userPath = nameof(Environment.CurrentDirectory), [StringSyntax("Json")] string defaultJson = "{}")
        {
            if (userPath == nameof(Environment.CurrentDirectory))
                userPath = Environment.CurrentDirectory;
            return MaaToolkitConfigInitOption(userPath, defaultJson);
        }
    }

    /// <inheritdoc cref="MaaToolkit"/>
    protected internal class AdbDeviceClass : IMaaToolkitAdbDevice
    {
        /// <inheritdoc/>
        public IMaaListBuffer<AdbDeviceInfo> Find(string adbPath = "")
        {
            var list = new AdbDeviceListBuffer();
            _ = string.IsNullOrWhiteSpace(adbPath)
                ? MaaToolkitAdbDeviceFind(list.Handle).ThrowIfFalse()
                : MaaToolkitAdbDeviceFindSpecified(adbPath, list.Handle).ThrowIfFalse();
            return list;
        }

        /// <inheritdoc/>
        public async Task<IMaaListBuffer<AdbDeviceInfo>> FindAsync(string adbPath = "")
        {
            var list = new AdbDeviceListBuffer();
            await Task.Run(() =>
            {
                _ = string.IsNullOrWhiteSpace(adbPath)
                    ? MaaToolkitAdbDeviceFind(list.Handle).ThrowIfFalse()
                    : MaaToolkitAdbDeviceFindSpecified(adbPath, list.Handle).ThrowIfFalse();
            });
            return list;
        }
    }

    /// <inheritdoc cref="MaaToolkit"/>
    protected internal class DesktopClass : IMaaToolkitDesktop
    {
        /// <inheritdoc/>
        public IMaaToolkitDesktopWindow Window { get; } = new DesktopWindowClass();
    }

    /// <inheritdoc cref="MaaToolkit"/>
    protected internal class DesktopWindowClass : IMaaToolkitDesktopWindow
    {
        /// <remarks>
        ///     Wrapper of <see cref="MaaToolkitDesktopWindowFindAll"/>.
        /// </remarks>
        /// <inheritdoc/>
        public IMaaListBuffer<DesktopWindowInfo> Find()
        {
            var list = new DesktopWindowListBuffer();
            _ = MaaToolkitDesktopWindowFindAll(list.Handle).ThrowIfFalse();
            return list;
        }
    }

    /// <inheritdoc cref="MaaToolkit"/>
    protected internal class MacOSClass : IMaaToolkitMacOS
    {
        /// <inheritdoc/>
        /// <remarks>
        ///     Wrapper of <see cref="MaaToolkitMacOSCheckPermission"/>.
        /// </remarks>
        public bool CheckPermission(MacOSPermission permission)
            => MaaToolkitMacOSCheckPermission((MaaMacOSPermission)permission);

        /// <inheritdoc/>
        /// <remarks>
        ///     Wrapper of <see cref="MaaToolkitMacOSRequestPermission"/>.
        /// </remarks>
        public bool RequestPermission(MacOSPermission permission)
            => MaaToolkitMacOSRequestPermission((MaaMacOSPermission)permission);

        /// <inheritdoc/>
        /// <remarks>
        ///     Wrapper of <see cref="MaaToolkitMacOSRevealPermissionSettings"/>.
        /// </remarks>
        public bool RevealPermissionSettings(MacOSPermission permission)
            => MaaToolkitMacOSRevealPermissionSettings((MaaMacOSPermission)permission);
    }

    /// <inheritdoc/>
    public IMaaToolkitIosDevice IosDevice { get; } = new IosDeviceClass();

    private sealed class IosDeviceClass : IMaaToolkitIosDevice
    {
        public bool Find(out IReadOnlyList<IosDeviceInfo> devices, out string warnings, IosConnectionMethod connectionMethod = IosConnectionMethod.Auto,
            [StringSyntax("Json")] string optionsJson = "{}", CancellationToken cancellationToken = default)
        {
            var list = MaaToolkitIOSDeviceListCreate();
            MaaInteroperationException.ThrowIf(list == 0);
            try
            {
                MaaToolkitIOSDeviceCancelCallback? cancel = cancellationToken.CanBeCanceled ? _ => cancellationToken.IsCancellationRequested : null;
                var success = MaaToolkitIOSDeviceFindWithOptions(connectionMethod, optionsJson, cancel, 0, list);
                warnings = MaaToolkitIOSDeviceListGetWarnings(list);
                var snapshot = new IosDeviceInfo[checked((int)MaaToolkitIOSDeviceListSize(list))];
                for (var i = 0; i < snapshot.Length; ++i)
                {
                    var device = MaaToolkitIOSDeviceListAt(list, (MaaSize)i);
                    snapshot[i] = new IosDeviceInfo(MaaToolkitIOSDeviceGetName(device), MaaToolkitIOSDeviceGetUdid(device),
                        MaaToolkitIOSDeviceGetState(device), MaaToolkitIOSDeviceGetConnections(device), MaaToolkitIOSDeviceGetScreencapMethods(device));
                }
                devices = snapshot;
                return success;
            }
            finally
            {
                MaaToolkitIOSDeviceListDestroy(list);
            }
        }
    }

    /// <inheritdoc/>
    public IReadOnlyList<HarmonyOSDeviceInfo> FindHarmonyOSDevices(string? hdcPath = null)
    {
        var list = MaaToolkitHarmonyOSDeviceListCreate();
        MaaInteroperationException.ThrowIf(list == 0);
        try
        {
            _ = hdcPath is null
                ? MaaToolkitHarmonyOSDeviceFind(list).ThrowIfFalse()
                : MaaToolkitHarmonyOSDeviceFindSpecified(hdcPath.RequireNoEmbeddedNul(nameof(hdcPath)), list).ThrowIfFalse();
            var devices = new HarmonyOSDeviceInfo[checked((int)MaaToolkitHarmonyOSDeviceListSize(list))];
            for (var i = 0; i < devices.Length; ++i)
            {
                var device = MaaToolkitHarmonyOSDeviceListAt(list, (MaaSize)i);
                devices[i] = new HarmonyOSDeviceInfo(MaaToolkitHarmonyOSDeviceGetName(device), MaaToolkitHarmonyOSDeviceGetHdcPath(device),
                    MaaToolkitHarmonyOSDeviceGetHdcSerial(device), MaaToolkitHarmonyOSDeviceGetScreencapMethods(device),
                    MaaToolkitHarmonyOSDeviceGetInputMethods(device), MaaToolkitHarmonyOSDeviceGetConfig(device));
            }
            return devices;
        }
        finally
        {
            MaaToolkitHarmonyOSDeviceListDestroy(list);
        }
    }

    /// <inheritdoc/>
    public IReadOnlyList<BrowserPageInfo> FindBrowserPages(BrowserConnection? connection = null)
    {
        var list = MaaToolkitBrowserPageListCreate();
        MaaInteroperationException.ThrowIf(list == 0);
        try
        {
            _ = BrowserConnectionNative.Invoke(connection ?? new BrowserConnection(), native => MaaToolkitBrowserPageFindAll(native, list)).ThrowIfFalse();
            var pages = new BrowserPageInfo[checked((int)MaaToolkitBrowserPageListSize(list))];
            for (var i = 0; i < pages.Length; ++i)
            {
                var page = MaaToolkitBrowserPageListAt(list, (MaaSize)i);
                pages[i] = new BrowserPageInfo(MaaToolkitBrowserPageGetTargetId(page), MaaToolkitBrowserPageGetTitle(page), new Uri(MaaToolkitBrowserPageGetUrl(page)));
            }
            return pages;
        }
        finally
        {
            MaaToolkitBrowserPageListDestroy(list);
        }
    }

    /// <inheritdoc/>
    public IReadOnlyList<GamescopeInstanceInfo> FindGamescopeInstances()
    {
        var list = MaaToolkitGamescopeInstanceListCreate();
        MaaInteroperationException.ThrowIf(list == 0);
        try
        {
            _ = MaaToolkitGamescopeInstanceFindAll(list).ThrowIfFalse();
            var snapshot = new GamescopeInstanceInfo[checked((int)MaaToolkitGamescopeInstanceListSize(list))];
            for (var i = 0; i < snapshot.Length; ++i)
            {
                var instance = MaaToolkitGamescopeInstanceListAt(list, (MaaSize)i);
                snapshot[i] = new GamescopeInstanceInfo(MaaToolkitGamescopeInstanceGetDisplayNo(instance),
                    MaaToolkitGamescopeInstanceGetPipeWireNodeId(instance), MaaToolkitGamescopeInstanceGetEisSocketPath(instance));
            }
            return snapshot;
        }
        finally
        {
            MaaToolkitGamescopeInstanceListDestroy(list);
        }
    }

    /// <inheritdoc/>
    public IMaaPortalHelper CreatePortalHelper() => new MaaPortalHelper();

    /// <inheritdoc/>
    public IMaaWin32ChildSession StartWin32ChildSessionProvider() => new MaaWin32ChildSession();
}
