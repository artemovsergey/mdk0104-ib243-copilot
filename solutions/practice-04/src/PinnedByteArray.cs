using System.Runtime.InteropServices;

namespace Practice04;

public sealed class PinnedByteArray : SafeHandle
{
    private readonly object _gate = new();

    public PinnedByteArray(byte[] bytes)
        : base(IntPtr.Zero, ownsHandle: true)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.Length == 0)
        {
            throw new ArgumentException(
                "The array must not be empty.", nameof(bytes));
        }

        var pin = GCHandle.Alloc(bytes, GCHandleType.Pinned);
        SetHandle(GCHandle.ToIntPtr(pin));
    }

    public IntPtr Address
    {
        get
        {
            lock (_gate)
            {
                ObjectDisposedException.ThrowIf(IsClosed, this);
                return GCHandle.FromIntPtr(handle).AddrOfPinnedObject();
            }
        }
    }

    public override bool IsInvalid => handle == IntPtr.Zero;

    protected override void Dispose(bool disposing)
    {
        lock (_gate)
        {
            base.Dispose(disposing);
        }
    }

    protected override bool ReleaseHandle()
    {
        GCHandle.FromIntPtr(handle).Free();
        handle = IntPtr.Zero;
        return true;
    }
}
