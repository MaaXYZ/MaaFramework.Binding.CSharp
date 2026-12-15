namespace MaaFramework.Binding;

/// <summary>Snapshot of an online HarmonyOS device discovered through HDC.</summary>
public sealed record HarmonyOSDeviceInfo(string Name, string HdcPath, string HdcSerial, HarmonyOSScreencapMethods ScreencapMethods,
    HarmonyOSInputMethods InputMethods, string Config);
