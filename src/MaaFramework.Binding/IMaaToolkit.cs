using MaaFramework.Binding.Buffers;
using System.Diagnostics.CodeAnalysis;

namespace MaaFramework.Binding;

/// <summary>
///     An interface defining wrapped members for MaaToolkit.
/// </summary>
public interface IMaaToolkit
{
    /// <summary>
    ///     Gets the MaaToolkit Config.
    /// </summary>
    IMaaToolkitConfig Config { get; }

    /// <summary>
    ///     Gets the MaaToolkit AdbDevice.
    /// </summary>
    IMaaToolkitAdbDevice AdbDevice { get; }

    /// <summary>
    ///     Gets the MaaToolkit Desktop.
    /// </summary>
    IMaaToolkitDesktop Desktop { get; }

    /// <summary>
    ///     Gets the MaaToolkit macOS helper.
    /// </summary>
    IMaaToolkitMacOS MacOS { get; }

    /// <summary>Discovers iOS devices over USB and Wi-Fi.</summary>
    IMaaToolkitIosDevice IosDevice => throw new NotSupportedException();

    /// <summary>Finds online HarmonyOS devices using the specified HDC executable or automatic discovery.</summary>
    IReadOnlyList<HarmonyOSDeviceInfo> FindHarmonyOSDevices(string? hdcPath = null) => throw new NotSupportedException();

    /// <summary>Lists HTTP(S) tabs for Attach or Endpoint. Chrome may prompt for approval.</summary>
    IReadOnlyList<BrowserPageInfo> FindBrowserPages(BrowserConnection? connection = null) => throw new NotSupportedException();

    /// <summary>Finds local Gamescope instances.</summary>
    IReadOnlyList<GamescopeInstanceInfo> FindGamescopeInstances() => throw new NotSupportedException();

    /// <summary>Creates a desktop portal screen capture session.</summary>
    IMaaPortalHelper CreatePortalHelper() => throw new NotSupportedException();

    /// <summary>Starts a Windows child desktop and its bundled Controller Provider.</summary>
    /// <remarks>Call on a worker thread because startup can wait for Windows sign-in.</remarks>
    IMaaWin32ChildSession StartWin32ChildSessionProvider() => throw new NotSupportedException();
}

/// <summary>
///     An interface defining wrapped members for MaaToolkit Config.
/// </summary>
public interface IMaaToolkitConfig
{
    /// <summary>
    ///     Initializes MaaToolkit option config.
    /// </summary>
    /// <param name="userPath">The user path. Default is <see cref="Environment.CurrentDirectory"/>.</param>
    /// <param name="defaultJson">The default config. Default is an empty json.</param>
    /// <returns><see langword="true"/> if the option config was initialized successfully; otherwise, <see langword="false"/>. </returns>
    bool InitOption(string userPath = nameof(Environment.CurrentDirectory), [StringSyntax("Json")] string defaultJson = "{}");
}

/// <summary>
///     An interface defining wrapped members for MaaToolkit Adb Device.
/// </summary>
public interface IMaaToolkitAdbDevice
{
    /// <summary>
    ///     Finds devices.
    /// </summary>
    /// <param name="adbPath">The specified adb path that devices connected to.</param>
    /// <returns>
    ///     The List of device information.
    /// </returns>
    /// <exception cref="MaaInteroperationException"/>
    IMaaListBuffer<AdbDeviceInfo> Find(string adbPath = "");

    /// <summary>
    ///     Finds devices in an asynchronous operation.
    /// </summary>
    /// <param name="adbPath">The specified adb path that devices connected to.</param>
    /// <returns>
    ///     The task object representing the asynchronous operation.
    /// </returns>
    /// <exception cref="MaaInteroperationException"/>
    Task<IMaaListBuffer<AdbDeviceInfo>> FindAsync(string adbPath = "");
}

/// <summary>
///     An interface defining wrapped members for MaaToolkit Desktop.
/// </summary>
public interface IMaaToolkitDesktop
{
    /// <summary>
    ///     Gets the MaaToolkit Desktop Window.
    /// </summary>
    IMaaToolkitDesktopWindow Window { get; }
}

/// <summary>
///     An interface defining wrapped members for MaaToolkit Desktop Window.
/// </summary>
public interface IMaaToolkitDesktopWindow
{
    /// <summary>
    ///     Finds all desktop windows.
    /// </summary>
    /// <returns>
    ///     The list of window information.
    /// </returns>
    /// <exception cref="MaaInteroperationException"/>
    IMaaListBuffer<DesktopWindowInfo> Find();
}

/// <summary>
///     An interface defining wrapped members for MaaToolkit macOS.
/// </summary>
public interface IMaaToolkitMacOS
{
    /// <summary>
    ///     Checks if the specified macOS permission is granted.
    /// </summary>
    /// <param name="permission">The permission to check.</param>
    /// <returns><see langword="true"/> if the permission is granted; otherwise, <see langword="false"/>.</returns>
    bool CheckPermission(MacOSPermission permission);

    /// <summary>
    ///     Requests the specified macOS permission.
    /// </summary>
    /// <param name="permission">The permission to request.</param>
    /// <returns><see langword="true"/> if the permission was granted; otherwise, <see langword="false"/>.</returns>
    bool RequestPermission(MacOSPermission permission);

    /// <summary>
    ///     Reveals the system permission settings for the specified macOS permission.
    /// </summary>
    /// <param name="permission">The permission to reveal settings for.</param>
    /// <returns><see langword="true"/> if the settings were revealed successfully; otherwise, <see langword="false"/>.</returns>
    bool RevealPermissionSettings(MacOSPermission permission);
}

/// <summary>Discovers iOS devices without pairing or starting a media session.</summary>
public interface IMaaToolkitIosDevice
{
    /// <summary>Returns discovery success, the device snapshot and any JSON warnings.</summary>
    bool Find(out IReadOnlyList<IosDeviceInfo> devices, out string warnings, IosConnectionMethod connectionMethod = IosConnectionMethod.Auto,
        [StringSyntax("Json")] string optionsJson = "{}", CancellationToken cancellationToken = default);
}

/// <summary>Owns a Windows RDP child session and its Controller Provider.</summary>
/// <remarks>
/// Dispose the bound tasker and IPC controller before disposing the session. Disposing the session
/// stops the Provider and disconnects the desktop without closing applications in that desktop.
/// </remarks>
public interface IMaaWin32ChildSession : IDisposable
{
    /// <summary>Gets the credential-bearing connection descriptor. Keep this value out of logs and saved settings.</summary>
    string Connection { get; }
}

/// <summary>Owns the portal session until its PipeWire descriptor is transferred.</summary>
public interface IMaaPortalHelper : IDisposable
{
    /// <summary>Opens the screen capture stream.</summary>
    bool OpenStream();

    /// <summary>Gets or sets whether to persist the session.</summary>
    bool Persist { get; set; }

    /// <summary>Gets or sets the portal restore token.</summary>
    string? RestoreToken { get; set; }

    /// <summary>Transfers the PipeWire file descriptor to the caller. Pass it to the controller or close it. Returns -1 before opening or after transfer. Create another helper for a new stream.</summary>
    int TakePipeWireFileDescriptor();

    /// <summary>Gets the PipeWire stream node ID.</summary>
    uint PipeWireNodeId { get; }
}
