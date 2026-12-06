using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MaaFramework.Binding;

/// <summary>An iOS discovery result with the USB and Wi-Fi candidates reported by xdb.</summary>
public record IosDeviceInfo(string Name, string Udid, string State, [StringSyntax("Json")] string ConnectionsJson, IosScreencapMethods ScreencapMethods)
{
    /// <summary>Gets the original candidate array, including any fields added by newer xdb servers.</summary>
    public string ConnectionsJson { get; } = ConnectionsJson;

    /// <summary>Gets the discovered connection candidates in their original order.</summary>
    public IReadOnlyList<IosConnectionInfo> Connections { get; } = Array.AsReadOnly(
        JsonSerializer.Deserialize(ConnectionsJson, IosDiscoveryJsonContext.Default.IosConnectionInfoArray)
        ?? throw new JsonException("Expected an array of iOS connection candidates."));
}

/// <summary>One transport candidate. Network and pairing details can be absent.</summary>
public record IosConnectionInfo(
    [property: JsonPropertyName("transport")] string Transport,
    [property: JsonPropertyName("address")] string? Address,
    [property: JsonPropertyName("port")] ushort? Port,
    [property: JsonPropertyName("interface")] string? InterfaceName,
    [property: JsonPropertyName("paired")] bool? Paired,
    [property: JsonPropertyName("pairing")] string? Pairing,
    [property: JsonPropertyName("connection_type")] string? ConnectionType)
{
    /// <summary>Gets the controller connection method for a known transport.</summary>
    public IosConnectionMethod? ConnectionMethod => Transport switch
    {
        "usb" => IosConnectionMethod.USB,
        "wifi" => IosConnectionMethod.WiFi,
        _ => null,
    };
}

[JsonSerializable(typeof(IosConnectionInfo[]))]
internal partial class IosDiscoveryJsonContext : JsonSerializerContext;
