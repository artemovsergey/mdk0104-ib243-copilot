using Practice06;

var command = args.FirstOrDefault() ?? "demo";
var bufferSize = args.Length > 1
    ? int.Parse(args[1])
    : 3;

switch (command)
{
    case "demo":
    {
        var root = Path.Combine(
            Path.GetTempPath(), $"practice06-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        var source = Path.Combine(root, "source.bin");
        var destination = Path.Combine(root, "copy.bin");

        try
        {
            byte[] data = [1, 2, 3, 4, 5, 6, 7, 8];
            await File.WriteAllBytesAsync(source, data);
            var copied = await AsyncFileCopier.CopyFileAsync(
                source, destination, bufferSize);
            var result = await File.ReadAllBytesAsync(destination);
            var hex = string.Join(
                "-", result.Select(value => value.ToString("X2")));
            Console.WriteLine(
                $"copied={copied} buffer={bufferSize} bytes={hex}");
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }

        break;
    }
    case "cancel":
    {
        using var source = new MemoryStream([1, 2, 3]);
        using var destination = new MemoryStream();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        try
        {
            await AsyncFileCopier.CopyAsync(
                source, destination, bufferSize, cancellation.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine(
                $"cancelled=true destination-length={destination.Length}");
        }

        break;
    }
    case "bad-buffer":
    {
        using var source = new MemoryStream();
        using var destination = new MemoryStream();
        try
        {
            await AsyncFileCopier.CopyAsync(
                source, destination, 0);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            Console.WriteLine(
                $"buffer=0 -> {exception.GetType().Name}");
        }

        break;
    }
    default:
        Console.Error.WriteLine("Use: demo [buffer], cancel, or bad-buffer.");
        return 2;
}

return 0;
