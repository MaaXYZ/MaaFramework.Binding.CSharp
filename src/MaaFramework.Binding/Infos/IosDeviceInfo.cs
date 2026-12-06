using System.Diagnostics.CodeAnalysis;

namespace MaaFramework.Binding;

/// <summary>An iOS discovery record. Connections contains a JSON array describing each transport.</summary>
public record IosDeviceInfo(string Name, string Udid, string State, [StringSyntax("Json")] string Connections, IosScreencapMethods ScreencapMethods);
