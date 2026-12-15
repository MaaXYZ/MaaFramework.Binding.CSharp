# C# wrappers for the [MaaFramework 6.1.0-rc.1 API](https://github.com/MaaXYZ/MaaFramework/tree/v6.1.0-rc.1)

## Enums

> [!TIP]
> If the name of an Enum ends in the ***plural***, it means that the Enum, with **Flags**Attribute, can contain more than one kind of information through **"bitwise OR"** operation.

- Enum Type

| Wrapper | MaaDef |
| --- | --- |
| MaaJobStatus | `MaaStatusEnum` |
| LoggingLevel | `MaaLoggingLevelEnum` |
| GlobalOption | `MaaGlobalOptionEnum` |
| ResourceOption | `MaaResOptionEnum` |
| ControllerOption | `MaaCtrlOptionEnum` |
| TaskerOption | `MaaTaskerOptionEnum` |
| InferenceDevice | `MaaInferenceDeviceEnum` |
| InferenceExecutionProvider | `MaaInferenceExecutionProviderEnum` |

- Macro Definition

| Wrapper | MaaDef |
| --- | --- |
| AdbScreencapMethods | `MaaAdbScreencapMethod` |
| AdbInputMethods | `MaaAdbInputMethod` |
| HarmonyOSScreencapMethods | `MaaHarmonyOSScreencapMethod` |
| BrowserInputMethod | `MaaBrowserInputMethod` |
| BrowserConnectionMode | `MaaBrowserConnectionMode` |
| HarmonyOSInputMethods | `MaaHarmonyOSInputMethod` |
| Win32ScreencapMethods | `MaaWin32ScreencapMethod` |
| Win32InputMethod | `MaaWin32InputMethod` |
| MacOSScreencapMethod | `MaaMacOSScreencapMethod` |
| MacOSInputMethod | `MaaMacOSInputMethod` |
| MacOSPermission | `MaaMacOSPermissionEnum` |
| IosScreencapMethods | `MaaIOSScreencapMethod` |
| IosConnectionMethod | `MaaIOSConnectionMethod` |
| LinuxScreencapMethod | `MaaLinuxScreencapMethod` |
| LinuxInputMethod | `MaaLinuxInputMethod` |
| GamepadType | `MaaGamepadType` |
| GamepadButton | `MaaGamepadButton` |
| GamepadTouch | `MaaGamepadTouch` |
| ControllerFeatures | `MaaControllerFeature` |

## MaaTaskJob : MaaJob

| Wrapper | Native API |
| --- | --- |
| MaaJob.Id | *The MaaId.* |
| MaaJob.Status | `MaaControllerStatus` <br> `MaaResourceStatus` <br> `MaaTaskerStatus` |
| MaaJob.Wait() <br> MaaTaskJob.WaitFor() | `MaaControllerWait` <br> `MaaResourceWait` <br> `MaaTaskerWait` |
| MaaTaskJob.Tasker | *A property used to simplify design of TaskDetail.Query* |
| MaaTaskJob.OverridePipeline() | `MaaTaskerOverridePipeline` |

A stop request can end running or queued tasks with `MaaJobStatus.Cancelled` (6000). `IsDone()` includes this status. The notification registry also dispatches `Tasker.Task.Cancelled` when a terminal event carries status 6000 under a legacy event name.

## IMaaCommon

Derived:
- IMaaController
- IMaaResource
- IMaaTasker
- IMaaAgentServer

| Wrapper | MaaDef |
| --- | --- |
| IMaaCommon.Callback | *Occurs when MaaFramework calls back.* |

## IMaaDisposableHandle : IMaaDisposable : IDisposable

IMaaDisposable Derived:
- IMaaDisposableHandle
  - IMaaAgentClient
  - IMaaController
  - IMaaResource
  - IMaaTasker
  - IMaaRectBuffer
  - IMaaImageBuffer
  - IMaaStringBuffer
  - IMaaListBuffer
    - MaaStringListBuffer
    - AdbDeviceListBuffer
    - DesktopWindowListBuffer
    - MaaImageListBuffer
- MaaImage

| Wrapper | MaaDef |
| --- | --- |
| IDisposable.Dispose() | *Destroys the unmanaged resources.* |
| IMaaDisposable.IsInvalid | *Indicates whether the unmanaged resources from MaaFramework are invalid.* |
| IMaaDisposable.ThrowOnInvalid | *Indicates whether an exception is thrown when current resources are invalid but still called.* |
| IMaaDisposable.IsStateless | *Indicates whether the current instance is stateless.* |
| IMaaDisposableHandle.Handle | *The unmanaged resource handle.* |
| IMaaDisposableHandle.SetHandleAsInvalid() | *Marks a handle as no longer available.* <br> *If you are not sure when to call it, please use IDisposable.Dispose() instead.* |

## MaaController : IMaaController

| Wrapper | Native API |
| --- | --- |
| MaaAdbController.ctor() | `MaaAdbControllerCreate` <br> `MaaControllerAddSink` |
| MaaWin32Controller.ctor() | `MaaWin32ControllerCreate` <br> `MaaControllerAddSink` |
| MaaMacOSController.ctor() | `MaaMacOSControllerCreate` <br> `MaaControllerAddSink` |
| MaaAndroidNativeController.ctor() | `MaaAndroidNativeControllerCreate` <br> `MaaControllerAddSink` |
| MaaCustomController.ctor() | `MaaCustomControllerCreateV2` <br> `MaaControllerAddSink` |
| MaaLibraryController.ctor() | `MaaCustomControllerCreateFromLibrary` |
| MaaLinuxController.ctor() | `MaaLinuxControllerCreate` |
| MaaKWinController.ctor() | `MaaKWinControllerCreate` |
| MaaIosController.ctor() | `MaaIOSControllerCreate` |
| MaaBrowserController.ctor() | `MaaBrowserControllerCreate` |
| MaaHarmonyOSController.ctor() | `MaaHarmonyOSControllerCreate` |
| MaaIpcController.ctor() | `MaaIpcControllerCreate` |
| MaaDbgController.ctor() | `MaaDbgControllerCreate` <br> `MaaControllerAddSink` |
| MaaReplayController.ctor() | `MaaReplayControllerCreate` <br> `MaaControllerAddSink` |
| MaaRecordController.ctor() | `MaaRecordControllerCreate` <br> `MaaControllerAddSink` |
| MaaPlayCoverController.ctor() | `MaaPlayCoverControllerCreate` <br> `MaaControllerAddSink` |
| MaaGamepadController.ctor() | `MaaGamepadControllerCreate` <br> `MaaControllerAddSink` |
| MaaWlRootsController.ctor() | `MaaWlRootsControllerCreate` <br> `MaaControllerAddSink` |
| IDisposable.Dispose() | `MaaControllerDestroy` |
| IMaaOption.SetOption() | `MaaControllerSetOption` |
| IMaaController.LinkStart() | `MaaControllerPostConnection` |
| IMaaController.Click() | `MaaControllerPostClickV2` |
| IMaaController.Swipe() | `MaaControllerPostSwipeV2` |
| IMaaController.PressKey() | `MaaControllerPostPressKey` |
| IMaaController.InputText() | `MaaControllerPostInputText` |
| IMaaController.StartApp() | `MaaControllerPostStartApp` |
| IMaaController.StopApp() | `MaaControllerPostStopApp` |
| IMaaController.TouchDown() | `MaaControllerPostTouchDown` |
| IMaaController.TouchMove() | `MaaControllerPostTouchMove` |
| IMaaController.TouchUp() | `MaaControllerPostTouchUp` |
| IMaaController.RelativeMove() | `MaaControllerPostRelativeMove` |
| IMaaController.Screencap() | `MaaControllerPostScreencap` |
| IMaaController.Scroll() | `MaaControllerPostScroll` |
| IMaaController.Inactive() | `MaaControllerPostInactive` |
| IMaaController.Shell() | `MaaControllerPostShell` |
| IMaaController.GetShellOutput() | `MaaControllerGetShellOutput` |
| IMaaPost.GetStatus() | `MaaControllerStatus` |
| IMaaPost.Wait() | `MaaControllerWait` |
| IMaaController.LinkStop() | `MaaControllerConnected` |
| IMaaController.GetCachedImage() | `MaaControllerCachedImage` |
| IMaaController.Uuid | `MaaControllerGetUuid` |
| IMaaController.GetResolution() | `MaaControllerGetResolution` |
| IMaaController.Info | `MaaControllerGetInfo` |
| IMaaDisposableHandle.Handle | *The MaaControllerHandle.* |

## MaaTasker : IMaaTasker

| Wrapper | Native API |
| --- | --- |
| MaaTasker.ctor() | `MaaTaskerCreate` <br> `MaaTaskerAddSink` <br> `MaaTaskerAddContextSink` |
| IDisposable.Dispose() | `MaaTaskerDestroy` |
| IMaaOption.SetOption() | `MaaTaskerSetOption` |
| IMaaTasker.Resource | `MaaTaskerBindResource` <br> `MaaTaskerGetResource` |
| IMaaTasker.Controller | `MaaTaskerBindController` <br> `MaaTaskerGetController` |
| IMaaTasker.Toolkit | *Easy to call Toolkit.* |
| IMaaTasker.Global | *Easy to call Global.* |
| IMaaTasker.IsInitialized | `MaaTaskerInited` |
| IMaaTasker.AppendTask() | `MaaTaskerPostTask` |
| IMaaTasker.AppendRecognition() | `MaaTaskerPostRecognition` |
| IMaaTasker.AppendAction() | `MaaTaskerPostAction` |
| IMaaPost.GetStatus() | `MaaTaskerStatus` |
| IMaaPost.Wait() | `MaaTaskerWait` |
| IMaaTasker.IsRunning | `MaaTaskerRunning` |
| IMaaTasker.Stop() | `MaaTaskerPostStop` |
| IMaaTasker.IsStopping | `MaaTaskerStopping` |
| IMaaTasker.ClearCache() | `MaaTaskerClearCache` |
| IMaaTasker.OverridePipeline() <br> MaaTaskJob.OverridePipeline() | `MaaTaskerOverridePipeline` |
| IMaaTasker.GetRecognitionDetail() <br> RecognitionDetail.Query() <br> NodeDetail.QueryRecognitionDetail() <br> TaskDetail.QueryRecognitionDetail() <br> MaaTaskJob.QueryRecognitionDetail() | `MaaTaskerGetRecognitionDetail` |
| IMaaTasker.GetRecognitionImageStatus() | `MaaTaskerGetRecognitionImageStatus` |
| IMaaTasker.GetActionDetail() <br> ActionDetail.Query() <br> NodeDetail.QueryActionDetail() <br> TaskDetail.QueryActionDetail() <br> MaaTaskJob.QueryActionDetail() | `MaaTaskerGetActionDetail` |
| IMaaTasker.GetNodeDetail() <br> NodeDetail.Query() <br> TaskDetail.QueryNodeDetail() <br> MaaTaskJob.QueryNodeDetail() | `MaaTaskerGetNodeDetail` |
| IMaaTasker.GetTaskDetail() <br> TaskDetail.Query() <br> MaaTaskJob.QueryTaskDetail() | `MaaTaskerGetTaskDetail` |
| IMaaTasker.GetLatestNode() <br> NodeDetail.QueryLatest() | `MaaTaskerGetLatestNode` |
| IMaaTasker.DisposeOptions | *Disposes the Resource or the Controller when Dispose() was invoked.* |
| IMaaDisposableHandle.Handle | *The MaaInstanceHandle.* |

## MaaResource : IMaaResource

| Wrapper | Native API |
| --- | --- |
| MaaResource.ctor() | `MaaResourceCreate` <br> `MaaResourceAddSink` |
| IDisposable.Dispose() | `MaaResourceDestroy` |
| IMaaResource.Register() | `MaaResourceRegisterCustomRecognition` <br> `MaaResourceRegisterCustomAction` |
| IMaaResource.Unregister() | `MaaResourceUnregisterCustomRecognition`  <br> `MaaResourceUnregisterCustomAction` |
| IMaaResource.Clear() | `MaaResourceClearCustomRecognition`  <br> `MaaResourceClearCustomAction` <br> `MaaResourceClear` |
| IMaaResource.AppendBundle() | `MaaResourcePostBundle` |
| IMaaResource.GetLoadDetail() | `MaaResourceGetLoadDetail` |
| IMaaResource.AppendOcrModel() | `MaaResourcePostOcrModel` |
| IMaaResource.AppendPipeline() | `MaaResourcePostPipeline` |
| IMaaResource.AppendImage() | `MaaResourcePostImage` |
| IMaaResource.OverridePipeline() | `MaaResourceOverridePipeline` |
| IMaaResource.OverrideNext() | `MaaResourceOverrideNext` |
| IMaaResource.OverrideImage() | `MaaResourceOverrideImage` |
| IMaaResource.GetNodeData() | `MaaResourceGetNodeData` |
| IMaaPost.GetStatus() | `MaaResourceStatus` |
| IMaaPost.Wait() | `MaaResourceWait` |
| IMaaResource.IsLoaded | `MaaResourceLoaded` |
| IMaaOption.SetOption() | `MaaResourceSetOption` |
| IMaaResource.Hash | `MaaResourceGetHash` |
| IMaaResource.NodeList | `MaaResourceGetNodeList` |
| IMaaResource.CustomRecognitionList | `MaaResourceGetCustomRecognitionList` |
| IMaaResource.CustomActionList | `MaaResourceGetCustomActionList` |
| IMaaResource.GetDefaultRecognitionParam() | `MaaResourceGetDefaultRecognitionParam` |
| IMaaResource.GetDefaultActionParam() | `MaaResourceGetDefaultActionParam` |
| IMaaDisposableHandle.Handle | *The MaaResourceHandle.* |

## MaaContext : IMaaContext

| Wrapper | Native API |
| --- | --- |
| IMaaContext.Handle | *The MaaContextHandle.* |
| IMaaContext.RunTask() | `MaaContextRunTask` |
| IMaaContext.RunRecognition() | `MaaContextRunRecognition` |
| IMaaContext.RunAction() | `MaaContextRunAction` |
| IMaaContext.RunRecognitionDirect() | `MaaContextRunRecognitionDirect` |
| IMaaContext.RunActionDirect() | `MaaContextRunActionDirect` |
| IMaaContext.WaitFreezes() | `MaaContextWaitFreezes` |
| IMaaContext.OverridePipeline() | `MaaContextOverridePipeline` |
| IMaaContext.OverrideNext() | `MaaContextOverrideNext` |
| IMaaContext.OverrideImage() | `MaaContextOverrideImage` |
| IMaaContext.GetNodeData() | `MaaContextGetNodeData` |
| IMaaContext.TaskJob | `MaaContextGetTaskId` |
| IMaaContext.Tasker | `MaaContextGetTasker` |
| IMaaContext.Clone() <br> ICloneable.Clone() | `MaaContextClone` |
| IMaaContext.SetAnchor() | `MaaContextSetAnchor` |
| IMaaContext.GetAnchor() | `MaaContextGetAnchor` |
| IMaaContext.GetHitCount() | `MaaContextGetHitCount` |
| IMaaContext.ClearHitCount() | `MaaContextClearHitCount` |

## Buffers.MaaStringBuffer : Buffers.IMaaStringBuffer

| Wrapper | Native API |
| --- | --- |
| MaaStringBuffer.ctor() | `MaaStringBufferCreate` |
| IDisposable.Dispose() | `MaaStringBufferDestroy` |
| IMaaStringBuffer.IsEmpty | `MaaStringBufferIsEmpty` |
| IMaaStringBuffer.TryClear() | `MaaStringBufferClear` |
| IMaaStringBuffer.TryGetValue() <br> MaaStringBuffer.TryGetValue() <br> object.ToString() | `MaaStringBufferGet` |
| IMaaStringBuffer.Size | `MaaStringBufferSize` |
| IMaaStringBuffer.TrySetValue() <br> MaaStringBuffer.TrySetValue() | `MaaStringBufferSet` <br> `MaaStringBufferSetEx` |
| IMaaBuffer.TryCopyTo() | *Optimization method for copying the same type of buffer.* |
| IMaaDisposableHandle.Handle | *The MaaStringBufferHandle.* |

## Buffers.MaaStringListBuffer : Buffers.MaaListBuffer : Buffers.IMaaListBuffer

> [!TIP]
> Be aware that the underlying implementation of `MaaListBuffer` stores the values of the Buffer in a fixed, contiguous memory space, rather than storing the references of the Buffer.

| Wrapper | Native API |
| --- | --- |
| MaaStringListBuffer.ctor() | `MaaStringListBufferCreate` |
| IDisposable.Dispose() | `MaaStringListBufferDestroy` |
| IMaaListBuffer.IsEmpty | `MaaStringListBufferIsEmpty` |
| IMaaListBuffer.MaaSizeCount <br> ICollection<>.Count | `MaaStringListBufferSize` |
| IMaaListBuffer.this[] <br> IMaaListBuffer.TryIndexOf() <br> IMaaBuffer.TryCopyTo() <br> IList<>.this[] <br> IList<>.IndexOf() <br> ICollection<>.Contains() <br> ICollection<>.CopyTo() <br> ICollection<>.Remove() | `MaaStringListBufferAt` |
| IMaaListBuffer.TryAdd() <br> IMaaBuffer.TryCopyTo() <br> ICollection<>.Add() <br> ICollection<>.CopyTo() | `MaaStringListBufferAppend` |
| IMaaListBuffer.TryRemoveAt() <br> IList<>.RemoveAt() <br> ICollection<>.Remove() | `MaaStringListBufferRemove` |
| IMaaListBuffer.TryClear() <br> ICollection<>.Clear() | `MaaStringListBufferClear` |
| ICollection<>.IsReadOnly | `false` |
| IEnumerable<>.GetEnumerator() <br> IEnumerable.GetEnumerator() | *Implemented by class Buffers.MaaListBuffer.Enumerator* |
| IMaaDisposableHandle.Handle | *The MaaStringListBufferHandle.* |
| MaaStringListBuffer.TryGetList() <br> MaaStringListBuffer.TrySetList() | *Static utility methods used to avoid creating instances of the class.* |

## Buffers.MaaImageBuffer : Buffers.IMaaImageBuffer

> [!TIP]
> We designed a tool record `MaaFramework.Binding.MaaImage`, for quickly loading external images, as well as in RecognitionDetail.

| Wrapper | Native API |
| --- | --- |
| MaaImageBuffer.ctor() | `MaaImageBufferCreate` |
| IDisposable.Dispose() | `MaaImageBufferDestroy` |
| IMaaImageBuffer.IsEmpty | `MaaImageBufferIsEmpty` |
| IMaaImageBuffer.TryClear() | `MaaImageBufferClear` |
| MaaImageBuffer.TryGetRawData() | `MaaImageBufferGetRawData` |
| MaaImageBuffer.TrySetRawData() | `MaaImageBufferSetRawData` |
| IMaaImageBuffer.GetInfo() <br> MaaImageBuffer.Width <br> MaaImageBuffer.Height <br> MaaImageBuffer.Channels <br> MaaImageBuffer.Type | `MaaImageBufferWidth` <br> `MaaImageBufferHeight` <br> `MaaImageBufferChannels` <br> `MaaImageBufferType` |
| IMaaImageBuffer.TryResize() <br> MaaImageBuffer.TryResize() | `MaaImageBufferResize` |
| IMaaImageBuffer.TryGetEncodedData() <br> MaaImageBuffer.TryGetEncodedData() | `MaaImageBufferGetEncoded` <br> `MaaImageBufferGetEncodedSize` |
| IMaaImageBuffer.TrySetEncodedData() <br> MaaImageBuffer.TrySetEncodedData() | `MaaImageBufferSetEncoded` |
| IMaaBuffer.TryCopyTo() | *Optimization method for copying the same type of buffer.* |
| IMaaDisposableHandle.Handle | *The MaaImageBufferHandle.* |

## Buffers.MaaImageListBuffer : Buffers.MaaListBuffer : Buffers.IMaaListBuffer

> [!TIP]
> Be aware that the underlying implementation of `MaaListBuffer` stores the values of the Buffer in a fixed, contiguous memory space, rather than storing the references of the Buffer.

> [!IMPORTANT]
> Please note that after using the `Clear`, `Remove`, or `Dispose` methods, all (or part, if using `Remove`) `MaaImageBuffer` instances will become unavailable.
>
> This is because the image types in CSharp have different implementations depending on the chosen framework. Therefore, `MaaImageListBuffer` is based on `MaaImageBuffer` and borrows the memory space from `MaaFramework`.
>
> This means that the CSharp Binding violates the design principles of MaaFramework Binding, but it avoids additional space and time consumption.

| Wrapper | Native API |
| --- | --- |
| MaaImageListBuffer.ctor() | `MaaImageListBufferCreate` |
| IDisposable.Dispose() | `MaaImageListBufferDestroy` |
| IMaaListBuffer.IsEmpty | `MaaImageListBufferIsEmpty` |
| IMaaListBuffer.MaaSizeCount <br> ICollection<>.Count | `MaaImageListBufferSize` |
| IMaaListBuffer.this[] <br> IMaaListBuffer.TryIndexOf() <br> IMaaBuffer.TryCopyTo() <br> IList<>.this[] <br> IList<>.IndexOf() <br> ICollection<>.Contains() <br> ICollection<>.CopyTo() <br> ICollection<>.Remove() | `MaaImageListBufferAt` |
| IMaaListBuffer.TryAdd() <br> IMaaBuffer.TryCopyTo() <br> ICollection<>.Add() <br> ICollection<>.CopyTo() | `MaaImageListBufferAppend` |
| IMaaListBuffer.TryRemoveAt() <br> IList<>.RemoveAt() <br> ICollection<>.Remove() | `MaaImageListBufferRemove` |
| IMaaListBuffer.TryClear() <br> ICollection<>.Clear() | `MaaImageListBufferClear` |
| ICollection<>.IsReadOnly | `false` |
| IEnumerable<>.GetEnumerator() <br> IEnumerable.GetEnumerator() | *Implemented by class Buffers.MaaListBuffer.Enumerator* |
| IMaaDisposableHandle.Handle | *The MaaImageListBufferHandle.* |
| MaaImageListBuffer.TryGetEncodedDataList() <br> MaaImageListBuffer.TryGetEncodedDataList() | *Static utility methods used to avoid creating instances of the class.* |

## Buffers.MaaRectBuffer : Buffers.IMaaRectBuffer

| Wrapper | Native API |
| --- | --- |
| MaaRectBuffer.ctor() | `MaaRectCreate` |
| IDisposable.Dispose() | `MaaRectDestroy` |
| IMaaRectBuffer.X <br> IMaaRectBuffer.Y <br> IMaaRectBuffer.Width <br> IMaaRectBuffer.Height <br> IMaaRectBuffer.TryGetValues() <br> IMaaRectBuffer.GetValues() <br> MaaRectBuffer.TryGetValues() <br> MaaRectBuffer.GetValues() | `MaaGetRectX` <br> `MaaGetRectY` <br> `MaaGetRectW` <br> `MaaGetRectH` |
| IMaaRectBuffer.TrySetValues() <br> MaaRectBuffer.TrySetValues() | `MaaRectSet` |
| IMaaBuffer.TryCopyTo() | *Optimization method for copying the same type of buffer.* |
| IMaaDisposableHandle.Handle | *The MaaRectHandle.* |

## MaaGlobal : IMaaGlobal

| Wrapper | Native API |
| --- | --- |
| IMaaOption.SetOption() | `MaaGlobalSetOption` |
| IMaaGlobal.LoadPlugin() | `MaaGlobalLoadPlugin` |
| IMaaGlobal.PluginList | `MaaGlobalGetPluginList` |
| IMaaGlobal.FlushPlugins() | `MaaGlobalFlushPlugins` |
| IMaaGlobal.ShutdownPlugins() | `MaaGlobalShutdownPlugins` |

## MaaUtility

| Wrapper | Native API |
| --- | --- |
| IMaaUtility.Version <br> NativeBindingContext.LibraryVersion | `MaaVersion` |

## MaaToolkit : IMaaToolkit

| Wrapper | Native API |
| --- | --- |
| MaaToolkit.ctor() <br> IMaaToolkit.Config.InitOption() | `MaaToolkitConfigInitOption` |
| IMaaToolkit.AdbDevice.Find() <br> IMaaToolkit.AdbDevice.FindAsync() | `MaaToolkitAdbDeviceFind` <br> `MaaToolkitAdbDeviceFindSpecified` |
| IMaaToolkit.Desktop.Window.Find() | `MaaToolkitDesktopWindowFindAll` |
| IMaaToolkit.MacOS.CheckPermission() | `MaaToolkitMacOSCheckPermission` |
| IMaaToolkit.MacOS.RequestPermission() | `MaaToolkitMacOSRequestPermission` |
| IMaaToolkit.MacOS.RevealPermissionSettings() | `MaaToolkitMacOSRevealPermissionSettings` |
| IMaaToolkit.IosDevice.Find() | `MaaToolkitIOSDeviceFindWithOptions` |
| IMaaToolkit.FindHarmonyOSDevices() | `MaaToolkitHarmonyOSDeviceFind` <br> `MaaToolkitHarmonyOSDeviceFindSpecified` |
| IMaaToolkit.FindBrowserPages() | `MaaToolkitBrowserPageFindAll` |
| IMaaToolkit.FindGamescopeInstances() | `MaaToolkitGamescopeInstanceFindAll` |
| IMaaToolkit.CreatePortalHelper() | `MaaToolkitPortalHelperCreate` |
| IMaaToolkit.StartWin32ChildSessionProvider() | `MaaToolkitWin32ChildSessionStartProvider` |
| IMaaWin32ChildSession.Dispose() | `MaaToolkitWin32ChildSessionDestroy` |

### Experimental gestures for iOS apps running on macOS

Pass `MacOSInputMethod.Gesture` to `MaaMacOSController` with a MaaFramework 6.1.0-beta.2 or later native runtime. If the packaged runtime is older, set `MAAFW_BINARY_PATH` to the directory containing the newer native binaries. Use the target app’s window ID, grant Accessibility permission, and grant Screen Recording permission if capturing the window. This mode does not require PlayCover and only supports contact 0. See the [MaaFramework control methods](https://github.com/MaaXYZ/MaaFramework/blob/v6.1.0-rc.1/docs/en_us/2.4-ControlMethods.md#macos-input) for the gesture limitations.

```csharp
using var controller = new MaaMacOSController(windowId, MacOSScreencapMethod.ScreenCaptureKit, MacOSInputMethod.Gesture);
```

### Controllers added in MaaFramework 6.1

Use a [MaaFramework 6.1 runtime](https://github.com/MaaXYZ/MaaFramework/tree/v6.1.0-rc.1) for `MaaHarmonyOSController`, `MaaIpcController`, and the Windows child session API. If you supply your own runtime, point `MAAFW_BINARY_PATH` to its native binaries.

- Use `FindHarmonyOSDevices()` to select an HDC path and device serial (6.1.0-rc.1 or later).
- For Chromium (6.1.0-rc.1 or later), use `FindBrowserPages(connection)` with Attach or Endpoint and pass the selected target ID and connection to `MaaBrowserController`. Launch requires an HTTP(S) URL and an empty target ID.
- IPC takes the connection descriptor supplied by a running Controller Provider. Treat the entire descriptor as a credential. The constructor connects and waits by default. If you use `LinkOption.None`, call `LinkStart().Wait()` and check the status before using the controller.
- On supported Windows builds, the Toolkit can start the bundled Provider in a child desktop. Start it off the UI thread because Windows may prompt for sign-in. Keep the child session alive until its taskers and controller have been disposed.

This example assumes `resource` is already loaded and `entry` is a task in that resource.

```csharp
using var session = await Task.Run(() => MaaToolkit.Shared.StartWin32ChildSessionProvider());
using var controller = new MaaIpcController(session.Connection);

const string command = """
    "C:\Program Files\Example\Example.exe" --windowed
    """;
_ = controller.StartApp(command).Wait().ThrowIfNot(MaaJobStatus.Succeeded);

using var tasker = new MaaTasker(controller, resource, DisposeOptions.None);
_ = tasker.AppendTask(entry).Wait().ThrowIfNot(MaaJobStatus.Succeeded);
_ = controller.StopApp("Example.exe").Wait().ThrowIfNot(MaaJobStatus.Succeeded);
```

The bundled Windows Provider starts the command in the child desktop. A successful start means the process was launched, not that its window is ready. To stop it, use the executable name, not its path. A custom Provider defines its own target formats. Leaving the `using` scope releases the tasker, controller, and session in that order.

## Buffers.AdbDeviceListBuffer : Buffers.MaaListBuffer : Buffers.IMaaListBuffer

> [!TIP]
> Be aware that the underlying implementation of `MaaListBuffer` stores the values of the Buffer in a fixed, contiguous memory space, rather than storing the references of the Buffer.

| Wrapper | Native API |
| --- | --- |
| AdbDeviceListBuffer.MaaToolkitAdbDeviceInfo <br>  : AdbDeviceInfo | `MaaToolkitAdbDeviceGetName` <br> `MaaToolkitAdbDeviceGetAdbPath` <br> `MaaToolkitAdbDeviceGetAddress` <br> `MaaToolkitAdbDeviceGetScreencapMethods` <br> `MaaToolkitAdbDeviceGetInputMethods` <br> `MaaToolkitAdbDeviceGetConfig` |
| AdbDeviceListBuffer.ctor() | `MaaToolkitAdbDeviceListCreate` |
| IDisposable.Dispose() | `MaaToolkitAdbDeviceListDestroy` |
| IMaaListBuffer.IsEmpty <br> IMaaListBuffer.MaaSizeCount <br> ICollection<>.Count | `MaaToolkitAdbDeviceListSize` |
| IMaaListBuffer.this[] <br> IMaaListBuffer.TryIndexOf() <br> IList<>.this[] <br> IList<>.IndexOf() <br> ICollection<>.Contains() | `MaaToolkitAdbDeviceListAt` |
| ICollection<>.IsReadOnly | `true` |
| IEnumerable<>.GetEnumerator() <br> IEnumerable.GetEnumerator() | *Implemented by class Buffers.MaaListBuffer.Enumerator* |
| IMaaDisposableHandle.Handle | *The MaaStringListBufferHandle.* |
| AdbDeviceListBuffer.TryGetList() | *Static utility methods used to avoid creating instances of the class.* |

## Buffers.DesktopWindowListBuffer : Buffers.MaaListBuffer : Buffers.IMaaListBuffer

> [!TIP]
> Be aware that the underlying implementation of `MaaListBuffer` stores the values of the Buffer in a fixed, contiguous memory space, rather than storing the references of the Buffer.

| Wrapper | Native API |
| --- | --- |
| DesktopWindowListBuffer.MaaToolkitDesktopWindowInfo <br>  : DesktopWindowInfo | `MaaToolkitDesktopWindowGetHandle` <br> `MaaToolkitDesktopWindowGetClassName` <br> `MaaToolkitDesktopWindowGetWindowName` |
| DesktopWindowListBuffer.ctor() | `MaaToolkitDesktopWindowListCreate` |
| IDisposable.Dispose() | `MaaToolkitDesktopWindowListDestroy` |
| IMaaListBuffer.IsEmpty <br> IMaaListBuffer.MaaSizeCount <br> ICollection<>.Count | `MaaToolkitDesktopWindowListSize` |
| IMaaListBuffer.this[] <br> IMaaListBuffer.TryIndexOf() <br> IList<>.this[] <br> IList<>.IndexOf() <br> ICollection<>.Contains() | `MaaToolkitDesktopWindowListAt` |
| ICollection<>.IsReadOnly | `true` |
| IEnumerable<>.GetEnumerator() <br> IEnumerable.GetEnumerator() | *Implemented by class Buffers.MaaListBuffer.Enumerator* |
| IMaaDisposableHandle.Handle | *The MaaStringListBufferHandle.* |
| DesktopWindowListBuffer.TryGetList() | *Static utility methods used to avoid creating instances of the class.* |

## MaaAgentClient : IMaaAgentClient

| Wrapper | Native API |
| --- | --- |
| MaaAgentClient.Create() | `MaaAgentClientCreateV2` |
| MaaAgentClient.CreateTcp() | `MaaAgentClientCreateTcp` |
| IDisposable.Dispose() | `MaaAgentClientDestroy` |
| IMaaAgentClient.Id | `MaaAgentClientIdentifier` |
| IMaaAgentClient.Tasker | `MaaAgentClientRegisterTaskerSink` |
| IMaaAgentClient.Controller | `MaaAgentClientRegisterControllerSink` |
| IMaaAgentClient.Resource | `MaaAgentClientBindResource` <br> `MaaAgentClientRegisterResourceSink` |
| IMaaAgentClient.LinkStart() <br> IMaaAgentClient.LinkStartUnlessProcessExit() | `MaaAgentClientConnect` |
| IMaaAgentClient.LinkStop() | `MaaAgentClientDisconnect` |
| IMaaAgentClient.IsConnected | `MaaAgentClientConnected` |
| IMaaAgentClient.IsAlive | `MaaAgentClientAlive` |
| IMaaAgentClient.SetTimeout() <br> IMaaAgentClient.Cancel() <br> IMaaAgentClient.CancelWith() | `MaaAgentClientSetTimeout` |
| IMaaAgentClient.CustomRecognitionList | `MaaAgentClientGetCustomRecognitionList` |
| IMaaAgentClient.CustomActionList | `MaaAgentClientGetCustomActionList` |
| IMaaAgentClient.AgentServerProcess | *A process created by LinkStart(), whose lifecycle is managed by the current class.* |
| IMaaAgentClient.AgentServerStartupMethod | *A delegate used to start the agent server process.* |
| MaaDisposableHandle.Handle | *The MaaAgentClientHandle.* |

## MaaAgentServer : IMaaAgentServer

| Wrapper | Native API |
| --- | --- |
| MaaAgentServer.CurrentId <br> IMaaAgentServer.WithIdentifier() | *Used to get and modify the identifier.* |
| IMaaCommon.Callback.add() | `MaaAgentServerAddTaskerSink` <br> `MaaAgentServerAddResourceSink` <br> `MaaAgentServerAddControllerSink` <br> `MaaAgentServerAddContextSink` |
| IMaaAgentServer.Register() | `MaaAgentServerRegisterCustomRecognition` <br> `MaaAgentServerRegisterCustomAction` |
| IMaaAgentServer.StartUp() | `MaaAgentServerStartUp` |
| IMaaAgentServer.ShutDown() | `MaaAgentServerShutDown` |
| IMaaAgentServer.Join() | `MaaAgentServerJoin` |
| IMaaAgentServer.Detach() | `MaaAgentServerDetach` |
