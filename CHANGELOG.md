### NuGet Link

[![](https://img.shields.io/badge/NuGet-Maa.Framework-%23004880)](https://www.nuget.org/packages/Maa.Framework/6.0.0) [![](https://img.shields.io/badge/NuGet-Maa.Framework.Native-%23004880)](https://www.nuget.org/packages/Maa.Framework.Native/6.0.0) [![](https://img.shields.io/badge/NuGet-Binding-%23004880)](https://www.nuget.org/packages/Maa.Framework.Binding/6.0.0) [![](https://img.shields.io/badge/NuGet-Native-%23004880)](https://www.nuget.org/packages/Maa.Framework.Binding.Native/6.0.0)

## What's Changed in v6.0.0

**Full Changelog**: https://github.com/MaaXYZ/MaaFramework.Binding.CSharp/compare/v5.10.0...v6.0.0

## Breaking changes

- Use [MaaFramework v6.0.0](https://github.com/MaaXYZ/MaaFramework/releases/tag/v6.0.0) when supplying native libraries separately. Custom controllers now use `MaaCustomControllerCreateV2` (#32).
- Handle `MaaJobStatus.Cancelled` (6000) as a terminal state for running and queued tasks. `IsDone()` includes it, and notification handlers use the status to recognize cancellation under legacy event names (#32).

### New features

- Add resource load diagnostics, recognition image retention settings and status, pipeline capture, and plugin management (#32) @MistEO
- Expose nested task and node transition events, Linux, KWin and iOS controllers, Gamescope discovery, and desktop portal sessions (#32) @MistEO
- Support custom controllers loaded from a library, deferred Win32 window binding, screenshot expansion, WebGPU, NCNN and WeChatOCR options (#32) @MistEO
- Add the Win32 `AnchoredTouch` input method (#31) @SweetSmellFox
