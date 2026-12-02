using System.Diagnostics;
using Practice07;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length != 1 || args[0] != "demo")
        {
            Console.Error.WriteLine("Использование: Practice07 demo");
            return 2;
        }

        var path = Path.Combine(
            Path.GetTempPath(),
            $"practice-07-{Guid.NewGuid():N}.bin");

        try
        {
            var data = new byte[1024 * 1024];
            for (var index = 0; index < data.Length; index++)
            {
                data[index] = (byte)(index % 251);
            }

            File.WriteAllBytes(path, data);

            var streamTimer = Stopwatch.StartNew();
            var streamResult = MappedFileScanner.ScanWithStream(path);
            streamTimer.Stop();

            var mappedTimer = Stopwatch.StartNew();
            var mappedResult = MappedFileScanner.ScanWithMemoryMap(path);
            mappedTimer.Stop();

            Console.WriteLine($"Размер файла: {data.Length} байт");
            Console.WriteLine(
                $"FileStream: {streamResult.ByteCount} байт, " +
                $"сумма={streamResult.ByteSum}, " +
                $"время={streamTimer.ElapsedMilliseconds} мс");
            Console.WriteLine(
                $"MemoryMappedFile: {mappedResult.ByteCount} байт, " +
                $"сумма={mappedResult.ByteSum}, " +
                $"время={mappedTimer.ElapsedMilliseconds} мс");
            Console.WriteLine(
                $"Результаты совпали: " +
                $"{(streamResult == mappedResult ? "да" : "нет")}");

            return streamResult == mappedResult ? 0 : 1;
        }
        finally
        {
            File.Delete(path);
        }
    }
}
