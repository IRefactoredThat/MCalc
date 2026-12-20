using Essentials.ResultType;

namespace Tests.ResultType;

[TestFixture]
public class ResultTests
{
    [Test]
    public void DefaultValueOfTheTypeIsStillAValue()
    {
        Result<int> result = 0;

        Assert.That(result.Value, Is.InstanceOf<int>());
    }

    [Test]
    public void DefaultResultIsNeitherAValueNorAnError()
    {
        Result<int> result = default;

        Assert.That(result.Value, Is.Null);
    }
}
