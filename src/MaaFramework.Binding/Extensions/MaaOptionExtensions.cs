using MaaFramework.Binding.Abstractions;

namespace MaaFramework.Binding;

#pragma warning disable S4136
#pragma warning disable CA1707 // 标识符不应包含下划线

/// <summary>
///     A static class providing extension methods for setting maa option.
/// </summary>
public static class MaaOptionExtensions
{
    /// <inheritdoc cref="ControllerOption.ScreenshotTargetLongSide"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_ScreenshotTargetLongSide(this IMaaOption<ControllerOption>? opt, int value)
        => opt?.SetOption(ControllerOption.ScreenshotTargetLongSide, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="ControllerOption.ScreenshotTargetShortSide"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_ScreenshotTargetShortSide(this IMaaOption<ControllerOption>? opt, int value)
        => opt?.SetOption(ControllerOption.ScreenshotTargetShortSide, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="ControllerOption.ScreenshotUseRawSize"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_ScreenshotUseRawSize(this IMaaOption<ControllerOption>? opt, bool value)
        => opt?.SetOption(ControllerOption.ScreenshotUseRawSize, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="ControllerOption.MouseLockFollow"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_MouseLockFollow(this IMaaOption<ControllerOption>? opt, bool value)
        => opt?.SetOption(ControllerOption.MouseLockFollow, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="ControllerOption.ScreenshotResizeMethod"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_ScreenshotResizeMethod(this IMaaOption<ControllerOption>? opt, int value)
        => opt?.SetOption(ControllerOption.ScreenshotResizeMethod, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="ControllerOption.BackgroundManagedKeys"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_BackgroundManagedKeys(this IMaaOption<ControllerOption>? opt, IEnumerable<int> value)
        => opt?.SetOption(ControllerOption.BackgroundManagedKeys, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="GlobalOption.LogDir"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_LogDir(this IMaaOption<GlobalOption>? opt, string value)
        => opt?.SetOption(GlobalOption.LogDir, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="GlobalOption.SaveDraw"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_SaveDraw(this IMaaOption<GlobalOption>? opt, bool value)
        => opt?.SetOption(GlobalOption.SaveDraw, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="GlobalOption.StdoutLevel"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_StdoutLevel(this IMaaOption<GlobalOption>? opt, LoggingLevel value)
        => opt?.SetOption(GlobalOption.StdoutLevel, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="GlobalOption.DebugMode"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_DebugMode(this IMaaOption<GlobalOption>? opt, bool value)
        => opt?.SetOption(GlobalOption.DebugMode, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="GlobalOption.SaveOnError"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_SaveOnError(this IMaaOption<GlobalOption>? opt, bool value)
        => opt?.SetOption(GlobalOption.SaveOnError, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="GlobalOption.DrawQuality"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_DrawQuality(this IMaaOption<GlobalOption>? opt, int value)
        => opt?.SetOption(GlobalOption.DrawQuality, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="GlobalOption.RecoImageCacheLimit"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_RecoImageCacheLimit(this IMaaOption<GlobalOption>? opt, nuint value)
        => opt?.SetOption(GlobalOption.RecoImageCacheLimit, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="ResourceOption.InferenceDevice"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_InferenceDevice(this IMaaOption<ResourceOption>? opt, int value)
        => opt?.SetOption(ResourceOption.InferenceDevice, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="ResourceOption.InferenceDevice"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_InferenceDevice(this IMaaOption<ResourceOption>? opt, InferenceDevice value)
        => opt?.SetOption(ResourceOption.InferenceDevice, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="ResourceOption.InferenceDevice"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_InferenceDevice(this IMaaOption<ResourceOption>? opt, InferenceCoreMLFlags value)
        => opt?.SetOption(ResourceOption.InferenceDevice, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="ResourceOption.InferenceExecutionProvider"/>
    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    public static bool SetOption_InferenceExecutionProvider(this IMaaOption<ResourceOption>? opt, InferenceExecutionProvider value)
        => opt?.SetOption(ResourceOption.InferenceExecutionProvider, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="IMaaOption{T}.SetOption{T}"/>
    private static bool SetOption_Inference<T>(this IMaaOption<ResourceOption>? opt, InferenceExecutionProvider executionProvider, T value)
    {
        ArgumentNullException.ThrowIfNull(opt);
        return opt.SetOption(ResourceOption.InferenceExecutionProvider, executionProvider)
            && opt.SetOption(ResourceOption.InferenceDevice, value);
    }

    /// <summary>
    ///     Sets inference execution provider and device.
    /// </summary>
    /// <param name="opt">The option.</param>
    /// <returns><see langword="true"/> if the option was set successfully; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"/>
    public static bool SetInference_UseAutoExecutionProvider(this IMaaOption<ResourceOption>? opt)
        => opt.SetOption_Inference(InferenceExecutionProvider.Auto, InferenceDevice.Auto);

    /// <inheritdoc cref="SetInference_UseAutoExecutionProvider"/>
    public static bool SetInference_UseCpu(this IMaaOption<ResourceOption>? opt)
        => opt.SetOption_Inference(InferenceExecutionProvider.CPU, InferenceDevice.CPU);

    /// <param name="opt">The option.</param>
    /// <param name="deviceId">The adapter id.</param>
    /// <inheritdoc cref="SetInference_UseAutoExecutionProvider"/>
    public static bool SetInference_UseDirectML(this IMaaOption<ResourceOption>? opt, int deviceId = (int)InferenceDevice.Auto)
        => opt.SetOption_Inference(InferenceExecutionProvider.DirectML, deviceId);

    /// <inheritdoc cref="SetInference_UseDirectML(IMaaOption{ResourceOption}?, int)"/>
    public static bool SetInference_UseDirectML(this IMaaOption<ResourceOption>? opt, InferenceDevice deviceId = InferenceDevice.Auto)
        => opt.SetOption_Inference(InferenceExecutionProvider.DirectML, deviceId);

    /// <param name="opt">The option.</param>
    /// <param name="coreMLFlags">The CoreML flags.</param>
    /// <remarks>
    ///     <para>Reference to <a href="https://github.com/microsoft/onnxruntime/blob/main/include/onnxruntime/core/providers/coreml/coreml_provider_factory.h">COREMLFlags</a>.</para>
    ///     <para>But you need to pay attention to the onnxruntime version we use, the latest flag may not be supported.</para>
    /// </remarks>
    /// <inheritdoc cref="SetInference_UseAutoExecutionProvider"/>
    public static bool SetInference_UseCoreML(this IMaaOption<ResourceOption>? opt, int coreMLFlags = (int)InferenceDevice.Auto)
        => opt.SetOption_Inference(InferenceExecutionProvider.CoreML, coreMLFlags);

    /// <inheritdoc cref="SetInference_UseCoreML(IMaaOption{ResourceOption}?, int)"/>
    public static bool SetInference_UseCoreML(this IMaaOption<ResourceOption>? opt, InferenceCoreMLFlags coreMLFlags = InferenceCoreMLFlags.Auto)
        => opt.SetOption_Inference(InferenceExecutionProvider.CoreML, coreMLFlags);

    /// <inheritdoc cref="SetInference_UseDirectML(IMaaOption{ResourceOption}?, int)"/>
    public static bool SetInference_UseWebGPU(this IMaaOption<ResourceOption>? opt, int deviceId = (int)InferenceDevice.Auto)
        => opt.SetOption_Inference(InferenceExecutionProvider.WebGPU, deviceId);

    /// <summary>Uses NCNN CPU inference on Android builds that include NCNN.</summary>
    public static bool SetInference_UseNCNN(this IMaaOption<ResourceOption>? opt)
        => opt.SetOption_Inference(InferenceExecutionProvider.NCNN, InferenceDevice.CPU);

    // not implemented
    // public static bool SetInference_UseCuda(this IMaaOption<ResourceOption>? opt, InferenceDevice device)
    //     => opt.SetOption_Inference(InferenceExecutionProvider.CUDA, InferenceDevice.Auto);
    // public static bool SetInference_UseCuda(this IMaaOption<ResourceOption>? opt, int nvidiaGpuId)
    //     => opt.SetOption_Inference(InferenceExecutionProvider.CUDA, nvidiaGpuId);

    /// <inheritdoc cref="GlobalOption.RecoImageRaw"/>
    public static bool SetOption_RecoImageRaw(this IMaaOption<GlobalOption>? opt, bool value)
        => opt?.SetOption(GlobalOption.RecoImageRaw, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="GlobalOption.RecoImageDraws"/>
    public static bool SetOption_RecoImageDraws(this IMaaOption<GlobalOption>? opt, bool value)
        => opt?.SetOption(GlobalOption.RecoImageDraws, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="GlobalOption.RecoImageCacheBytes"/>
    public static bool SetOption_RecoImageCacheBytes(this IMaaOption<GlobalOption>? opt, nuint value)
        => opt?.SetOption(GlobalOption.RecoImageCacheBytes, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="GlobalOption.CaptureConfig"/>
    public static bool SetOption_CaptureConfig(this IMaaOption<GlobalOption>? opt, bool value)
        => opt?.SetOption(GlobalOption.CaptureConfig, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="ResourceOption.WeChatOCR"/>
    public static bool SetOption_WeChatOCR(this IMaaOption<ResourceOption>? opt, string value)
        => opt?.SetOption(ResourceOption.WeChatOCR, value) ?? throw new ArgumentNullException(nameof(opt));

    /// <inheritdoc cref="ControllerOption.ScreenshotTargetExpand"/>
    public static bool SetOption_ScreenshotTargetExpand(this IMaaOption<ControllerOption>? opt, int width, int height)
        => opt?.SetOption(ControllerOption.ScreenshotTargetExpand, new[] { width, height }) ?? throw new ArgumentNullException(nameof(opt));
}
