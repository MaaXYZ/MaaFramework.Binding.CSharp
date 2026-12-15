using System.Runtime.InteropServices;
using System.Text;

namespace MaaFramework.Binding.Interop.Native;

[StructLayout(LayoutKind.Sequential)]
internal readonly unsafe struct BrowserConnectionNative
{
    private readonly BrowserConnectionMode _mode;
    private readonly byte* _userDataDir;
    private readonly byte* _endpoint;
    private readonly byte* _url;
    private readonly byte* _executable;
    private readonly byte _headless;
    private readonly int _width;
    private readonly int _height;

    private BrowserConnectionNative(BrowserConnection connection, byte* directory, byte* endpoint, byte* url, byte* executable)
    {
        _mode = connection.Mode;
        _userDataDir = directory;
        _endpoint = endpoint;
        _url = url;
        _executable = executable;
        _headless = (byte)(connection.Headless ? 1 : 0);
        _width = connection.Width;
        _height = connection.Height;
    }

    // The framework borrows the UTF-8 buffers only for the duration of the call.
    internal static T Invoke<T>(BrowserConnection connection, Func<nint, T> call)
    {
        ArgumentNullException.ThrowIfNull(connection);
        fixed (byte* directory = Encode(connection.UserDataDir, nameof(connection.UserDataDir)),
            endpoint = Encode(connection.Endpoint, nameof(connection.Endpoint)),
            url = Encode(connection.Url?.OriginalString, nameof(connection.Url)),
            executable = Encode(connection.Executable, nameof(connection.Executable)))
        {
            var native = new BrowserConnectionNative(connection, directory, endpoint, url, executable);
            return call((nint)(&native));
        }
    }

    private static byte[]? Encode(string? value, string name)
        => value is null ? null : Encoding.UTF8.GetBytes(value.RequireNoEmbeddedNul(name) + '\0');
}
