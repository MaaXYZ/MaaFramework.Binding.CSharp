namespace MaaFramework.Binding;

/// <summary>How the browser controller connects to Chrome.</summary>
public enum BrowserConnectionMode
{
    /// <summary>Use a local Chrome profile.</summary>
    Attach = 0,
    /// <summary>Start and own a browser process.</summary>
    Launch = 1,
    /// <summary>Connect to a Chrome DevTools endpoint.</summary>
    Endpoint = 2,
}
