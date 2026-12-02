using System.Threading.Tasks;

[TestClass]
public sealed class SynchronizationTests
{
    [TestMethod]
    public void RaceReproducer_ControlsLostUpdate()
    {
        Assert.AreEqual(1, RaceReproducer.ReproduceLostUpdate());
    }

    [TestMethod]
    public void SharedCounter_PreservesConcurrentIncrements()
    {
        var counter = new SharedCounter();

        Parallel.For(0, 8, _ =>
        {
            for (var i = 0; i < 1000; i++)
            {
                counter.Increment();
            }
        });

        Assert.AreEqual(8000, counter.Value);
    }

    [TestMethod]
    public void TransfersInOppositeDirections_PreserveTotalAndFinish()
    {
        var first = new Account(1000);
        var second = new Account(1000);

        Parallel.For(0, 4000, index =>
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

        Assert.AreEqual(2000m, first.Balance + second.Balance);
    }

    [TestMethod]
    public void Transfer_RejectsNonPositiveAmount()
    {
        var first = new Account(10);
        var second = new Account(10);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => first.TransferTo(second, 0));
    }

    [TestMethod]
    public void Transfer_RejectsInsufficientFundsWithoutChangingBalances()
    {
        var first = new Account(5);
        var second = new Account(10);

        Assert.ThrowsExactly<InvalidOperationException>(
            () => first.TransferTo(second, 6));

        Assert.AreEqual(5m, first.Balance);
        Assert.AreEqual(10m, second.Balance);
    }
}
