[TestClass]
public sealed class DiagnosticWorkloadTests
{
    private readonly DiagnosticWorkload _workload = new();

    [TestMethod]
    public void BaselineAndIndexedMethods_ReturnSameDemoCount()
    {
        var (records, keys) = DiagnosticWorkload.CreateDemoInput();

        Assert.AreEqual(
            _workload.CountMatchesBaseline(records, keys),
            _workload.CountMatchesIndexed(records, keys));
        Assert.AreEqual(10000L, _workload.CountMatchesIndexed(records, keys));
    }

    [TestMethod]
    public void BothMethods_HandleEmptyInputs()
    {
        Assert.AreEqual(
            0L,
            _workload.CountMatchesBaseline([], [1, 2]));
        Assert.AreEqual(
            0L,
            _workload.CountMatchesIndexed([1, 2], []));
    }

    [TestMethod]
    public void DuplicateKeysDoNotDuplicateRecordMatches()
    {
        int[] records = [1, 1, 2, 3];
        int[] keys = [1, 1, 3, 3];

        Assert.AreEqual(
            3L,
            _workload.CountMatchesBaseline(records, keys));
        Assert.AreEqual(
            3L,
            _workload.CountMatchesIndexed(records, keys));
    }

    [TestMethod]
    public void BothMethods_HandleNegativeAndRepeatedIds()
    {
        int[] records = [-2, -1, -2, 0, 1, -1];
        int[] keys = [-2, 1];

        Assert.AreEqual(
            3L,
            _workload.CountMatchesBaseline(records, keys));
        Assert.AreEqual(
            3L,
            _workload.CountMatchesIndexed(records, keys));
    }

    [TestMethod]
    public void Methods_RejectNullInputs()
    {
        Assert.ThrowsExactly<ArgumentNullException>(
            () => _workload.CountMatchesBaseline(null!, []));
        Assert.ThrowsExactly<ArgumentNullException>(
            () => _workload.CountMatchesIndexed([], null!));
    }
}
