using System.Threading;

public sealed class SharedCounter
{
    private readonly object _gate = new();
    private int _value;

    public int Value
    {
        get
        {
            lock (_gate)
            {
                return _value;
            }
        }
    }

    public void Increment()
    {
        lock (_gate)
        {
            _value++;
        }
    }
}

public static class RaceReproducer
{
    public static int ReproduceLostUpdate()
    {
        var barrier = new Barrier(2);
        var value = 0;

        void IncrementFromSnapshot()
        {
            var seen = value;
            barrier.SignalAndWait();
            value = seen + 1;
        }

        var first = new Thread(IncrementFromSnapshot);
        var second = new Thread(IncrementFromSnapshot);

        first.Start();
        second.Start();
        first.Join();
        second.Join();
        barrier.Dispose();

        return value;
    }
}

public sealed class Account
{
    private static long _nextId;
    private readonly object _gate = new();
    private decimal _balance;

    public Account(decimal openingBalance)
    {
        if (openingBalance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(openingBalance));
        }

        Id = Interlocked.Increment(ref _nextId);
        _balance = openingBalance;
    }

    public long Id { get; }

    public decimal Balance
    {
        get
        {
            lock (_gate)
            {
                return _balance;
            }
        }
    }

    public void TransferTo(Account destination, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(destination);

        if (ReferenceEquals(this, destination))
        {
            throw new ArgumentException(
                "Source and destination must be different.",
                nameof(destination));
        }

        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        var first = Id < destination.Id ? this : destination;
        var second = ReferenceEquals(first, this) ? destination : this;

        Monitor.Enter(first._gate);
        try
        {
            Monitor.Enter(second._gate);
            try
            {
                if (_balance < amount)
                {
                    throw new InvalidOperationException(
                        "The source account has insufficient funds.");
                }

                _balance -= amount;
                destination._balance += amount;
            }
            finally
            {
                Monitor.Exit(second._gate);
            }
        }
        finally
        {
            Monitor.Exit(first._gate);
        }
    }
}
