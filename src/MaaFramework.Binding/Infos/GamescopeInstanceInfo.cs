namespace MaaFramework.Binding;

/// <summary>The display number, PipeWire node and EIS input socket of a Gamescope instance.</summary>
public record GamescopeInstanceInfo(uint DisplayNumber, uint PipeWireNodeId, string EisSocketPath);
