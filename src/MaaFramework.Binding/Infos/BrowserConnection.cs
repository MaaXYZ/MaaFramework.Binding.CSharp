namespace MaaFramework.Binding;

/// <summary>Connection options for Chromium. Attach uses the local Chrome profile by default.</summary>
/// <param name="Mode">How to reach the browser.</param>
/// <param name="UserDataDir">Profile directory for Attach or Launch.</param>
/// <param name="Endpoint">HTTP or browser WebSocket address for Endpoint.</param>
/// <param name="Url">HTTP(S) URL to open in Launch mode.</param>
/// <param name="Executable">Optional browser path for Launch.</param>
/// <param name="Headless">Start without a window in Launch mode.</param>
/// <param name="Width">Launch viewport width, paired with Height. Zero uses the default.</param>
/// <param name="Height">Launch viewport height, paired with Width. Zero uses the default.</param>
public sealed record BrowserConnection(BrowserConnectionMode Mode = BrowserConnectionMode.Attach, string? UserDataDir = null,
    string? Endpoint = null, Uri? Url = null, string? Executable = null, bool Headless = false, int Width = 0, int Height = 0);

/// <summary>An HTTP(S) page available to an attached browser controller.</summary>
public sealed record BrowserPageInfo(string TargetId, string Title, Uri Url);
