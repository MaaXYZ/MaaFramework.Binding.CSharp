using MaaFramework.Binding.Abstractions;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using static MaaFramework.Binding.Interop.Native.MaaBuffer;

namespace MaaFramework.Binding.Buffers;

/// <summary>
///     A class providing a reference implementation for Maa Image Buffer section of <see cref="MaaFramework.Binding.Interop.Native.MaaBuffer"/>.
/// </summary>
public class MaaImageBuffer : MaaDisposableHandle<MaaImageBufferHandle>, IMaaImageBuffer<MaaImageBufferHandle>, IMaaImageBufferStatic<MaaImageBufferHandle>
{
    /// <inheritdoc/>
    [ExcludeFromCodeCoverage(Justification = "Debugger display.")]
    public override string ToString() => IsInvalid
        ? $"Invalid {GetType().Name}"
        : $"{GetType().Name}: {Width}x{Height} {{ {nameof(Channels)} = {Channels}, {nameof(Type)} = {Type} }}";

    internal sealed class NullImageBuffer : MaaImageBuffer { internal NullImageBuffer() : base(MaaImageBufferHandle.Zero) { } }

    /// <summary>
    ///     Represents a null instance of the <see cref="MaaImageBuffer"/> type.
    /// </summary>
    public static MaaImageBuffer Null { get; } = new NullImageBuffer();

    /// <inheritdoc/>
    public bool TryCopyTo(MaaImageBufferHandle bufferHandle) => TrySetRawData(
            handle: bufferHandle,
            data: MaaImageBufferGetRawData(Handle),
            width: MaaImageBufferWidth(Handle),
            height: MaaImageBufferHeight(Handle),
            type: MaaImageBufferType(Handle));

    /// <inheritdoc/>
    public bool TryCopyTo(IMaaImageBuffer buffer) => buffer switch
    {
        MaaImageBuffer native => TryCopyTo(native.Handle),
        null => false,
        _ => TryGetEncodedData(out ReadOnlySpan<byte> data) && buffer.TrySetEncodedData(data),
    };

    /// <summary>
    ///     Creates a <see cref="MaaImageBuffer"/> instance.
    /// </summary>
    /// <param name="handle">The MaaImageBufferHandle.</param>
    public MaaImageBuffer(MaaImageBufferHandle handle)
        : base(invalidHandleValue: MaaImageBufferHandle.Zero)
    {
        SetHandle(handle, needReleased: false);
    }

    /// <inheritdoc cref="MaaImageBuffer(MaaImageBufferHandle)"/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaImageBufferCreate"/>.
    /// </remarks>
    public MaaImageBuffer()
            : base(invalidHandleValue: MaaImageBufferHandle.Zero)
    {
        SetHandle(MaaImageBufferCreate(), needReleased: true);
    }

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaImageBufferDestroy"/>.
    /// </remarks>
    protected override void ReleaseHandle(MaaImageBufferHandle handle)
        => MaaImageBufferDestroy(handle);

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaImageBufferIsEmpty"/>.
    /// </remarks>
    public bool IsEmpty => MaaImageBufferIsEmpty(Handle);

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaImageBufferClear"/>.
    /// </remarks>
    public bool TryClear()
        => MaaImageBufferClear(Handle);

    /// <inheritdoc/>
    public ImageInfo GetInfo() => new
    (
        Width: MaaImageBufferWidth(Handle),
        Height: MaaImageBufferHeight(Handle),
        Channels: MaaImageBufferChannels(Handle),
        Type: MaaImageBufferType(Handle)
    );

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaImageBufferWidth"/>.
    /// </remarks>
    public int Width => MaaImageBufferWidth(Handle);

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaImageBufferHeight"/>.
    /// </remarks>
    public int Height => MaaImageBufferHeight(Handle);

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaImageBufferChannels"/>.
    /// </remarks>
    public int Channels => MaaImageBufferChannels(Handle);

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaImageBufferType"/>.
    /// </remarks>
    public int Type => MaaImageBufferType(Handle);

    #region Other

    /// <inheritdoc/>
    public bool TryResize(int width, int height)
        => TryResize(Handle, width, height);

    /// <inheritdoc/>
    /// <remarks>
    ///     Wrapper of <see cref="MaaImageBufferResize"/>.
    /// </remarks>
    public static bool TryResize(MaaImageBufferHandle handle, int width, int height)
        => MaaImageBufferResize(handle, width, height);

    #endregion

    #region EncodedData

    /// <inheritdoc/>
    public bool TryGetEncodedData([MaybeNullWhen(false)] out byte[] data)
        => TryGetEncodedData(Handle, out data);

    /// <inheritdoc/>
    public bool TryGetEncodedData([MaybeNullWhen(false)] out Stream data)
        => TryGetEncodedData(Handle, out data);

    /// <inheritdoc/>
    public bool TryGetEncodedData(out ReadOnlySpan<byte> data)
        => TryGetEncodedData(Handle, out data);

    /// <inheritdoc/>
    public static unsafe bool TryGetEncodedData(MaaImageBufferHandle handle, [MaybeNullWhen(false)] out byte[] data)
    {
        if (!TryGetEncodedData(handle, out var dataHandle, out var maaSize))
        {
            data = default;
            return false;
        }

        var size = (int)maaSize;
        if (size < 0 || size > Array.MaxLength)
        {
            data = [];
            return false;
        }

        data = new ReadOnlySpan<byte>((void*)dataHandle, size).ToArray();
        return true;
    }

    /// <inheritdoc/>
    public static unsafe bool TryGetEncodedData(MaaImageBufferHandle handle, [MaybeNullWhen(false)] out Stream data)
    {
        if (!TryGetEncodedData(handle, out var dataHandle, out var maaSize))
        {
            data = default;
            return false;
        }

        var size = (long)maaSize;
        if (size < 0)
        {
            data = new UnmanagedMemoryStream((byte*)dataHandle, 0);
            return false;
        }

        data = new UnmanagedMemoryStream((byte*)dataHandle, size);
        return true;
    }

    /// <inheritdoc/>
    public static unsafe bool TryGetEncodedData(MaaImageBufferHandle handle, out ReadOnlySpan<byte> data)
    {
        if (!TryGetEncodedData(handle, out var dataHandle, out var maaSize))
        {
            data = default;
            return false;
        }

        var size = (int)maaSize;
        if (size < 0)
        {
            data = new ReadOnlySpan<byte>((void*)dataHandle, 0);
            return false;
        }

        data = new ReadOnlySpan<byte>((void*)dataHandle, size);
        return true;
    }

    /// <param name="handle">The MaaImageBufferHandle.</param>
    /// <param name="data">The image data (PNG).</param>
    /// <param name="size">The encoded size.</param>
    /// <inheritdoc cref="TryGetEncodedData(MaaImageBufferHandle, out byte[])"/>
    public static bool TryGetEncodedData(MaaImageBufferHandle handle, out MaaImageEncodedData data, out MaaSize size)
    {
        size = MaaImageBufferGetEncodedSize(handle);
        if (size == 0)
        {
            data = default;
            return false;
        }
        data = MaaImageBufferGetEncoded(handle);
        return true;
    }

    /// <inheritdoc/>
    public static bool TryGetEncodedData([MaybeNullWhen(false)] out byte[] data, Func<MaaImageBufferHandle, bool> writeBuffer)
    {
        ArgumentNullException.ThrowIfNull(writeBuffer);
        var handle = MaaImageBufferCreate();
        try
        {
            if (!writeBuffer.Invoke(handle))
            {
                data = default;
                return false;
            }

            return TryGetEncodedData(handle, out data);
        }
        finally
        {
            MaaImageBufferDestroy(handle);
        }
    }

    /// <inheritdoc/>
    public bool TrySetEncodedData(byte[] data)
        => TrySetEncodedData(Handle, data);

    /// <inheritdoc/>
    public bool TrySetEncodedData(Stream data)
        => TrySetEncodedData(Handle, data);

    /// <inheritdoc/>
    public bool TrySetEncodedData(ReadOnlySpan<byte> data)
        => TrySetEncodedData(Handle, data);

    /// <inheritdoc/>
    public static unsafe bool TrySetEncodedData(MaaImageBufferHandle handle, byte[] data)
    {
        fixed (byte* __array_native = &global::System.Runtime.InteropServices.Marshalling.ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(data))
        {
            return TrySetEncodedData(handle, (MaaImageEncodedData)__array_native, (MaaSize)(data?.Length ?? 0));
        }
    }

    /// <inheritdoc/>
    public static unsafe bool TrySetEncodedData(MaaImageBufferHandle handle, Stream data)
    {
        if (data is null || !data.CanRead)
            return false;

        if (data.CanSeek)
            data.Position = 0;

        var size = (MaaSize)(data.Length - data.Position);
        if (data is UnmanagedMemoryStream unmanagedMemoryStream)
        {
            return TrySetEncodedData(handle, (MaaImageEncodedData)unmanagedMemoryStream.PositionPointer, size);
        }

        var intSize = (int)size;
        if (data is MemoryStream memoryStream && memoryStream.TryGetBuffer(out var seg))
        {
            var span = new ReadOnlySpan<byte>(seg.Array, seg.Offset + (int)memoryStream.Position, intSize);
            return TrySetEncodedData(handle, span);
        }

        var array = ArrayPool<byte>.Shared.Rent(intSize); // using NativeMemory.Alloc if data is too big and necessary
        try
        {
            if (data.Read(array, 0, intSize) == 0)
                return true;

            fixed (byte* __array_native = &global::System.Runtime.InteropServices.Marshalling.ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(array))
            {
                return TrySetEncodedData(handle, (MaaImageEncodedData)__array_native, size);
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(array);
        }
    }

    /// <inheritdoc/>
    public static unsafe bool TrySetEncodedData(MaaImageBufferHandle handle, ReadOnlySpan<byte> data)
    {
        fixed (byte* __array_native = &MemoryMarshal.GetReference(data))
        {
            return TrySetEncodedData(handle, (MaaImageEncodedData)__array_native, (MaaSize)data.Length);
        }
    }

    /// <param name="handle">The MaaImageBufferHandle.</param>
    /// <param name="data">The image data (PNG).</param>
    /// <param name="size">The encoded size.</param>
    /// <inheritdoc cref="TrySetEncodedData(MaaImageBufferHandle, ReadOnlySpan{byte})"/>
    public static bool TrySetEncodedData(MaaImageBufferHandle handle, MaaImageEncodedData data, MaaSize size)
        => MaaImageBufferSetEncoded(handle, data, size);

    /// <inheritdoc/>
    public static bool TrySetEncodedData(byte[] data, Func<MaaImageBufferHandle, bool> readBuffer)
    {
        ArgumentNullException.ThrowIfNull(readBuffer);
        var handle = MaaImageBufferCreate();
        try
        {
            return TrySetEncodedData(handle, data) && readBuffer.Invoke(handle);
        }
        finally
        {
            MaaImageBufferDestroy(handle);
        }
    }

    /// <inheritdoc/>
    public static bool TrySetEncodedData(Stream data, Func<MaaImageBufferHandle, bool> readBuffer)
    {
        ArgumentNullException.ThrowIfNull(readBuffer);
        var handle = MaaImageBufferCreate();
        try
        {
            return TrySetEncodedData(handle, data) && readBuffer.Invoke(handle);
        }
        finally
        {
            MaaImageBufferDestroy(handle);
        }
    }

    /// <inheritdoc/>
    public static bool TrySetEncodedData(ReadOnlySpan<byte> data, Func<MaaImageBufferHandle, bool> readBuffer)
    {
        ArgumentNullException.ThrowIfNull(readBuffer);
        var handle = MaaImageBufferCreate();
        try
        {
            return TrySetEncodedData(handle, data) && readBuffer.Invoke(handle);
        }
        finally
        {
            MaaImageBufferDestroy(handle);
        }
    }

    #endregion

    #region RawData

    /// <inheritdoc cref="TryGetRawData(MaaImageBufferHandle, out MaaImageRawData, out int, out int, out int)"/>
    public bool TryGetRawData(out MaaImageRawData data)
        => TryGetRawData(Handle, out data);

    /// <inheritdoc cref="TryGetRawData(MaaImageBufferHandle, out MaaImageRawData, out int, out int, out int)"/>
    public bool TryGetRawData(out MaaImageRawData data, out int width, out int height, out int type)
        => TryGetRawData(Handle, out data, out width, out height, out type);

    /// <inheritdoc cref="TryGetRawData(MaaImageBufferHandle, out MaaImageRawData, out int, out int, out int)"/>
    public static bool TryGetRawData(MaaImageBufferHandle handle, out MaaImageRawData data)
    {
        data = MaaImageBufferGetRawData(handle);
        return data != default;
    }

    /// <summary>
    ///     Gets the image raw data.
    /// </summary>
    /// <param name="handle">The MaaImageBufferHandle.</param>
    /// <param name="data">The image data (cv::Mat::data).</param>
    /// <param name="width">The image width.</param>
    /// <param name="height">The image height.</param>
    /// <param name="type">The image type.</param>
    /// <returns><see langword="true"/> if the image raw data was got successfully; otherwise, <see langword="false"/>.</returns>
    /// <remarks>
    ///     Wrapper of <see cref="MaaImageBufferGetRawData"/>.
    /// </remarks>
    public static bool TryGetRawData(MaaImageBufferHandle handle, out MaaImageRawData data, out int width, out int height, out int type)
    {
        if (!TryGetRawData(handle, out data))
        {
            width = height = type = default;
            return false;
        }

        width = MaaImageBufferWidth(handle);
        height = MaaImageBufferHeight(handle);
        type = MaaImageBufferType(handle);
        return true;
    }

    /// <inheritdoc cref="TrySetRawData(MaaImageBufferHandle, MaaImageBufferHandle, int, int, int)"/>
    public bool TrySetRawData(MaaImageRawData data, int width, int height, int type)
        => TrySetRawData(Handle, data, width, height, type);

    /// <summary>
    ///     Sets the image raw data.
    /// </summary>
    /// <param name="handle">The MaaImageBufferHandle.</param>
    /// <param name="data">The image(cv::Mat::data) data.</param>
    /// <param name="width">The image width.</param>
    /// <param name="height">The image height.</param>
    /// <param name="type">The image type.</param>
    /// <returns><see langword="true"/> if the image raw data was set successfully; otherwise, <see langword="false"/>.</returns>
    public static bool TrySetRawData(MaaImageBufferHandle handle, MaaImageRawData data, int width, int height, int type)
        => MaaImageBufferSetRawData(handle, data, width, height, type);

    #endregion
}
