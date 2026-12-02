using System.Threading.Tasks;

if (args.Length != 1)
{
    Console.Error.WriteLine("usage: Practice10 race|safe|transfers");
    return 2;
}

switch (args[0])
{
    case "race":
    {
        var result = RaceReproducer.ReproduceLostUpdate();
        Console.WriteLine($"race expected=2 actual={result}");
        return 0;
    }
    case "safe":
    {
        var counter = new SharedCounter();
        Parallel.For(0, 4, _ =>
        {
            for (var i = 0; i < 5000; i++)
            {
                counter.Increment();
            }
        });

        Console.WriteLine(
            $"safe expected=20000 actual={counter.Value}");
        return 0;
    }
    case "transfers":
    {
        var first = new Account(1000);
        var second = new Account(1000);

        Parallel.For(0, 2000, index =>
        {
            if (index % 2 == 0)
            {
                first.TransferTo(second, 0.01m);
            }
            else
            {
                second.TransferTo(first, 0.01m);
            }
        });

        Console.WriteLine(
            $"transfers=2000 total={first.Balance + second.Balance:0.##}");
        return 0;
    }
    default:
        Console.Error.WriteLine("usage: Practice10 race|safe|transfers");
        return 2;
}
