using System.Runtime.InteropServices;

namespace Practice04;

public sealed unsafe class NativeByteBuffer : SafeHandle
{
    public const int MaxLength = 1_048_576;

    private readonly object _gate = new();

    public NativeByteBuffer(int length)
        : base(IntPtr.Zero, ownsHandle: true)
    {
        if (length is < 1 or > MaxLength)
        {
            throw new ArgumentOutOfRangeException(nameof(length));
        }

        Length = length;
        SetHandle(Marshal.AllocHGlobal(length));
    }

    public int Length { get; }

    public override bool IsInvalid => handle == IntPtr.Zero;

    public byte Read(int index)
    {
        lock (_gate)
        {
            EnsureOpen();
            ValidateIndex(index);
            return ((byte*)handle)[index];
        }
    }

    public void Write(int index, byte value)
    {
        lock (_gate)
        {
            EnsureOpen();
            ValidateIndex(index);
            ((byte*)handle)[index] = value;
        }
    }

    public void CopyFrom(byte[] source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.Length != Length)
        {
            throw new ArgumentException(
                "The source length must match the buffer length.",
                nameof(source));
        }

        lock (_gate)
        {
            EnsureOpen();
            fixed (byte* sourcePointer = source)
            {
                Buffer.MemoryCopy(
                    sourcePointer,
                    (byte*)handle,
                    Length,
                    source.Length);
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        lock (_gate)
        {
            base.Dispose(disposing);
        }
    }

    protected override bool ReleaseHandle()
    {
        Marshal.FreeHGlobal(handle);
        handle = IntPtr.Zero;
        return true;
    }

    private void EnsureOpen()
    {
        ObjectDisposedException.ThrowIf(IsClosed, this);
    }

    private void ValidateIndex(int index)
    {
        if ((uint)index >= (uint)Length)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }
}
