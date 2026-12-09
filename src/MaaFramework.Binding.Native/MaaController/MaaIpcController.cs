using MaaFramework.Binding.Interop.Native;
using System.Diagnostics.CodeAnalysis;
using static MaaFramework.Binding.Interop.Native.MaaController;

namespace MaaFramework.Binding;

/// <summary>Connects to a listening Controller Provider.</summary>
public class MaaIpcController : MaaController
{
    /// <summary>Creates a controller using the descriptor supplied by the Provider.</summary>
    /// <param name="connection">JSON with a loopback TCP endpoint and a per-launch token. Treat it as a credential.</param>
    /// <param name="link">Whether to connect and perform the handshake on construction.</param>
    /// <param name="check">Whether to throw if the initial connection fails.</param>
    /// <exception cref="ArgumentException">The descriptor contains a NUL character.</exception>
    public MaaIpcController([StringSyntax("Json")] string connection, LinkOption link = LinkOption.Start, CheckStatusOption check = CheckStatusOption.ThrowIfNotSucceeded)
        : base(MaaIpcControllerCreate(connection.RequireNoEmbeddedNul(nameof(connection))), link, check, "IPC Provider")
    {
    }
}
