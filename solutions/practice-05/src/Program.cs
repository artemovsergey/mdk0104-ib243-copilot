using Practice05;

var command = args.FirstOrDefault() ?? "demo";
var record = new DeviceRecord(17, 215, 2);

switch (command)
{
    case "demo":
    case "hex":
    {
        using var stream = new MemoryStream();
        BinaryCatalog.Write(stream, [record]);
        var bytes = stream.ToArray();

        if (command == "hex")
        {
            Console.WriteLine($"hex={Convert.ToHexString(bytes)}");
            break;
        }

        stream.Position = 0;
        var restored = BinaryCatalog.Read(stream);
        Console.WriteLine(
            $"records={restored.Count} id={restored[0].Id} " +
            $"temp={restored[0].TemperatureTenths} " +
            $"status={restored[0].Status}");
        break;
    }
    case "bad-header":
    {
        using var stream = new MemoryStream(new byte[9]);
        try
        {
            BinaryCatalog.Read(stream);
        }
        catch (InvalidDataException exception)
        {
            Console.WriteLine($"bad header -> {exception.GetType().Name}");
        }

        break;
    }
    default:
        Console.Error.WriteLine("Use: demo, hex, or bad-header.");
        return 2;
}

return 0;
