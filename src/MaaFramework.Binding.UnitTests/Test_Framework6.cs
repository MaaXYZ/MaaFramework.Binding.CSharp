using MaaFramework.Binding.Buffers;
using MaaFramework.Binding.Custom;
using MaaFramework.Binding.Notification;
using System.Text.Json;

namespace MaaFramework.Binding.UnitTests;

[TestClass]
public class Test_Framework6
{
    [TestMethod]
    public void MacOSGestureInputMatchesNativeValue()
        => Assert.AreEqual(4UL, (ulong)MacOSInputMethod.Gesture);

    [TestMethod]
    public void BrowserLaunchDoesNotStartUntilConnected()
    {
        var launch = new BrowserConnection(BrowserConnectionMode.Launch, Url: new Uri("https://example.org"), Headless: true, Width: 800, Height: 600);
        using var controller = new MaaBrowserController("", launch, BrowserInputMethod.Touch, LinkOption.None);
        Assert.IsFalse(controller.IsConnected);
        _ = Assert.ThrowsExactly<MaaInteroperationException>(() => new MaaBrowserController("tab", launch, link: LinkOption.None));
        _ = Assert.ThrowsExactly<MaaInteroperationException>(() => new MaaBrowserController("", launch with { Height = 0 }, link: LinkOption.None));
        _ = Assert.ThrowsExactly<MaaInteroperationException>(() => MaaToolkit.Shared.FindBrowserPages(launch));
    }

    [TestMethod]
    public void BrowserPagePreservesLongUrls()
    {
        var url = "https://example.org/#" + new string('a', 70_000);
        var page = new BrowserPageInfo("tab", "Long URL", url);
        Assert.AreEqual(url, page.Url);
    }

    [TestMethod]
    public void DiscoveryRejectsInvalidArguments()
    {
        _ = Assert.ThrowsExactly<ArgumentException>(() => MaaToolkit.Shared.FindHarmonyOSDevices("hdc\0ignored"));
        _ = Assert.ThrowsExactly<MaaInteroperationException>(() => MaaToolkit.Shared.FindHarmonyOSDevices(Path.Combine(Path.GetTempPath(), "missing-hdc")));
        var connection = new BrowserConnection(BrowserConnectionMode.Endpoint, Endpoint: "http://localhost\0ignored");
        _ = Assert.ThrowsExactly<ArgumentException>(() => MaaToolkit.Shared.FindBrowserPages(connection));
    }

    [TestMethod]
    public void HarmonyOSControllerCanBeCreatedWithoutConnecting()
    {
        using var controller = new MaaHarmonyOSController("hdc", link: LinkOption.None);
        Assert.IsFalse(controller.IsConnected);
        _ = Assert.ThrowsExactly<MaaInteroperationException>(() =>
            new MaaHarmonyOSController("hdc", configJson: "[]", link: LinkOption.None));
    }

    [TestMethod]
    public void IpcControllerCanBeCreatedWithoutConnecting()
    {
        using var controller = new MaaIpcController("""{"endpoint":"tcp://127.0.0.1:12345","token":"test"}""", LinkOption.None);
        Assert.IsFalse(controller.IsConnected);
    }

    [TestMethod]
    public void IpcControllerRejectsInvalidConnectionWithoutDisclosingToken()
    {
        const string descriptor = """{"endpoint":"invalid","token":"fixture-token"}""";
        var error = Assert.ThrowsExactly<MaaInteroperationException>(() => new MaaIpcController(descriptor, LinkOption.None));
        Assert.DoesNotContain("fixture-token", error.ToString());
    }

    [TestMethod]
    public void IpcControllerRejectsEmbeddedNulWithoutDisclosingToken()
    {
        const string descriptor = """{"endpoint":"tcp://127.0.0.1:12345","token":"fixture-token"}""" + "\0ignored";
        var error = Assert.ThrowsExactly<ArgumentException>(() =>
        {
            using var controller = new MaaIpcController(descriptor, LinkOption.None);
        });
        Assert.AreEqual("connection", error.ParamName);
        Assert.DoesNotContain("fixture-token", error.ToString());
    }

    [TestMethod]
    public void IpcAppOperationsRejectEmbeddedNulBeforePosting()
    {
        using var controller = new MaaIpcController("""{"endpoint":"tcp://127.0.0.1:12345","token":"test"}""", LinkOption.None);
        IMaaController abstraction = controller;
        const string input = "Example.exe\0ignored";
        var startError = Assert.ThrowsExactly<ArgumentException>(() => controller.StartApp(input));
        var stopError = Assert.ThrowsExactly<ArgumentException>(() => abstraction.StopApp(input));
        Assert.AreEqual("intent", startError.ParamName);
        Assert.AreEqual("intent", stopError.ParamName);
        Assert.IsNull(controller.LastJob);
    }

    [TestMethod]
    public void Win32ChildSessionProviderFailsOnUnsupportedPlatform()
    {
        if (OperatingSystem.IsWindows())
            Assert.Inconclusive("This test exercises the native stub on non-Windows platforms.");

        _ = Assert.ThrowsExactly<MaaInteroperationException>(() => MaaToolkit.Shared.StartWin32ChildSessionProvider());
    }

    [TestMethod]
    public void LoadDetailReportsMissingPath()
    {
        using var resource = new MaaResource();
        var missing = Path.Combine(Common.BundlePath, "missing-bundle");
        var load = resource.AppendBundle(missing);
        Assert.AreEqual(MaaJobStatus.Failed, load.Wait());
        Assert.IsTrue(resource.GetLoadDetail(load.Id, out var detail));
        using var json = JsonDocument.Parse(detail);
        Assert.AreEqual((int)MaaJobStatus.Failed, json.RootElement.GetProperty("status").GetInt32());
        Assert.AreEqual("path_not_found", json.RootElement.GetProperty("errors")[0].GetProperty("code").GetString());
        Assert.IsFalse(resource.GetLoadDetail(0, out _));
    }

    [TestMethod]
    public void VersionedControllerCapturesThroughManagedCallbacks()
    {
        using var controller = new MaaCustomController(new ImageController());
        Assert.IsTrue(controller.IsConnected);
        Assert.AreEqual(nameof(ImageController), controller.Uuid);
        Assert.IsTrue(controller.SetOption_ScreenshotTargetExpand(480, 270));
        Assert.AreEqual(MaaJobStatus.Succeeded, controller.Screencap().Wait());
        using var image = new MaaImageBuffer();
        Assert.IsTrue(controller.GetCachedImage(image));
        Assert.AreEqual(480, image.Width);
        Assert.AreEqual(270, image.Height);
    }

    [TestMethod]
    public void SharedCallbacksStayAliveUntilTheLastControllerIsDisposed()
    {
        var api = new ImageController();
        using var last = new MaaCustomController(api);
        using (var first = new MaaCustomController(api))
        {
            Assert.AreEqual(last.Uuid, first.Uuid);
        }
        Assert.AreEqual(0, api.DisposeCount);
        Assert.AreEqual(MaaJobStatus.Succeeded, last.Screencap().Wait());
        last.Dispose();
        Assert.AreEqual(1, api.DisposeCount);
    }

    [TestMethod]
    public void StopCancelsRunningAndQueuedTasks()
    {
        using var controller = new MaaCustomController(new ImageController());
        using var resource = new MaaResource(Common.BundlePath);
        using var tasker = new MaaTasker(controller, resource, DisposeOptions.None);
        using var started = new ManualResetEventSlim();
        tasker.Callback += (_, e) =>
        {
            if (e.Message == MaaMsg.Tasker.Task.Starting)
                started.Set();
        };

        var running = tasker.AppendTask("EmptyNode", """{"EmptyNode":{"pre_delay":10000}}""");
        Assert.IsTrue(started.Wait(TimeSpan.FromSeconds(10)));
        var queued = tasker.AppendTask("EmptyNode");
        _ = tasker.Stop().Wait();
        Assert.AreEqual(MaaJobStatus.Cancelled, running.Wait());
        Assert.AreEqual(MaaJobStatus.Cancelled, queued.Wait());
        Assert.IsTrue(queued.Status.IsDone());
    }

    [TestMethod]
    [DataRow(MaaMsg.Tasker.Task.Succeeded)]
    [DataRow(MaaMsg.Tasker.Task.Failed)]
    [DataRow(MaaMsg.Tasker.Task.Cancelled)]
    public void CancelledTaskNotificationUsesStatus(string message)
    {
        var registry = new NotificationHandlerRegistry();
        TaskerTaskDetail? received = null;
        registry.Tasker.Task.Cancelled += (_, e) => received = e;
        var args = new MaaCallbackEventArgs(message, """{"task_id":42,"status":6000,"reason":"cancelled"}""", MaaHandleType.Tasker);
        registry.OnCallback(this, args);
        Assert.AreEqual(MaaJobStatus.Cancelled, received?.Status);
        Assert.AreEqual(42L, received?.TaskId);
        Assert.AreEqual("cancelled", received?.Reason);
    }

    [TestMethod]
    public void RecognitionImageStatusTracksCompletedRecognition()
    {
        using var controller = new MaaCustomController(new ImageController());
        using var resource = new MaaResource(Common.BundlePath);
        using var tasker = new MaaTasker(controller, resource, DisposeOptions.None);
        Assert.IsFalse(tasker.GetRecognitionImageStatus(0, out _));
        var job = tasker.AppendTask("EmptyNode");
        Assert.AreEqual(MaaJobStatus.Succeeded, job.Wait());
        var node = job.QueryNodeDetail();
        Assert.IsNotNull(node);
        Assert.IsTrue(tasker.GetRecognitionImageStatus(node.RecognitionId, out var status));
        Assert.IsFalse(string.IsNullOrEmpty(status));
    }

    [TestMethod]
    public void PortalSettingsRoundTripBeforeOpeningStream()
    {
        if (!OperatingSystem.IsLinux())
            Assert.Inconclusive("Desktop portals are available on Linux.");

        using var portal = MaaToolkit.Shared.CreatePortalHelper();
        portal.Persist = true;
        portal.RestoreToken = "previous-session";
        Assert.IsTrue(portal.Persist);
        Assert.AreEqual("previous-session", portal.RestoreToken);
        Assert.AreEqual(-1, portal.TakePipeWireFileDescriptor());
        Assert.IsNotNull(MaaToolkit.Shared.FindGamescopeInstances());
    }

    [TestMethod]
    public void IosConnectionsExposeTransportAndPreserveRawFields()
    {
        const string candidates = """
            [
              {"transport":"usb","connection_type":"USB"},
              {"transport":"wifi","address":"fe80::1%4","port":49153,"interface":"en4",
               "paired":true,"pairing":"record_present","connection_type":"RemotePairing"},
              {"transport":"new-transport","future":42}
            ]
            """;
        var device = new IosDeviceInfo("iPhone", "udid", "paired", candidates, IosScreencapMethods.Default);
        Assert.AreEqual(candidates, device.ConnectionsJson);
        Assert.AreEqual(3, device.Connections.Count);
        Assert.AreEqual(IosConnectionMethod.USB, device.Connections[0].ConnectionMethod);
        Assert.IsNull(device.Connections[0].Port);
        var wifi = device.Connections[1];
        Assert.AreEqual(IosConnectionMethod.WiFi, wifi.ConnectionMethod);
        Assert.AreEqual("fe80::1%4", wifi.Address);
        Assert.AreEqual((ushort)49153, wifi.Port);
        Assert.AreEqual("en4", wifi.InterfaceName);
        Assert.IsTrue(wifi.Paired);
        Assert.AreEqual("record_present", wifi.Pairing);
        Assert.AreEqual("RemotePairing", wifi.ConnectionType);
        Assert.AreEqual("new-transport", device.Connections[2].Transport);
        Assert.IsNull(device.Connections[2].ConnectionMethod);
    }

    [TestMethod]
    public void CancelledIosDiscoveryReturnsDiagnostics()
    {
        using var cancel = new CancellationTokenSource();
        cancel.Cancel();
        Assert.IsFalse(MaaToolkit.Shared.IosDevice.Find(out var devices, out var warnings, cancellationToken: cancel.Token));
        Assert.AreEqual(0, devices.Count);
        using var json = JsonDocument.Parse(warnings);
        Assert.AreEqual(JsonValueKind.Array, json.RootElement.ValueKind);
    }

    private sealed class ImageController : IMaaCustomController
    {
        private readonly byte[] _image = File.ReadAllBytes(Common.ImagePath);
        public string Name { get; set; } = nameof(ImageController);
        public bool Connect() => true;
        public bool Connected() => true;
        public bool RequestUuid(IMaaStringBuffer buffer) => buffer.TrySetValue(Name);
        public ControllerFeatures GetFeatures() => ControllerFeatures.None;
        public bool GetInfo(IMaaStringBuffer buffer) => buffer.TrySetValue("{}");
        public bool Screencap(IMaaImageBuffer buffer) => buffer.TrySetEncodedData(_image);
        public bool Inactive() => true;

        public bool StartApp(string intent) => false;
        public bool StopApp(string intent) => false;
        public bool Click(int x, int y) => false;
        public bool Swipe(int x1, int y1, int x2, int y2, int duration) => false;
        public bool TouchDown(int contact, int x, int y, int pressure) => false;
        public bool TouchMove(int contact, int x, int y, int pressure) => false;
        public bool TouchUp(int contact) => false;
        public bool ClickKey(int keycode) => false;
        public bool InputText(string text) => false;
        public bool KeyDown(int keycode) => false;
        public bool KeyUp(int keycode) => false;
        public bool Scroll(int dx, int dy) => false;
        public bool RelativeMove(int dx, int dy) => false;
        public bool Shell(string cmd, long millisecondsTimeout, IMaaStringBuffer buffer) => false;
        public int DisposeCount { get; private set; }
        public void Dispose() => ++DisposeCount;
    }
}
