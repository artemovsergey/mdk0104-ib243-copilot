using Practice04;

var command = args.FirstOrDefault() ?? "sample";

switch (command)
{
    case "sample":
    {
        using var buffer = new NativeByteBuffer(4);
        byte[] bytes = [0x2A, 0x00, 0xFF, 0x10];
        buffer.CopyFrom(bytes);

        var result = Enumerable.Range(0, buffer.Length)
            .Select(index => buffer.Read(index).ToString("X2"));
        Console.WriteLine($"bytes={string.Join("-", result)}");
        break;
    }
    case "bounds":
    {
        using var buffer = new NativeByteBuffer(4);
        try
        {
            buffer.Read(buffer.Length);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            Console.WriteLine($"index=4 -> {exception.GetType().Name}");
        }

        break;
    }
    case "disposed":
    {
        var buffer = new NativeByteBuffer(1);
        buffer.Dispose();
        try
        {
            buffer.Read(0);
        }
        catch (ObjectDisposedException exception)
        {
            Console.WriteLine(
                $"read after Dispose -> {exception.GetType().Name}");
        }

        break;
    }
    case "pinned":
    {
        byte[] bytes = [0x10, 0x20, 0x30];
        using var pin = new PinnedByteArray(bytes);
        Console.WriteLine(
            $"pinned-length={bytes.Length} " +
            $"address-valid={pin.Address != IntPtr.Zero}");
        break;
    }
    default:
        Console.Error.WriteLine(
            "Use: sample, bounds, disposed, or pinned.");
        return 2;
}

return 0;
