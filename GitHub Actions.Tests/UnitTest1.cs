namespace GitHub_Actions.Tests;

public class UnitTest1
{
    [Fact]
    public void Test1_ShouldPass()
    {
        var value = 2 + 2;
        Assert.Equal(4, value);
    }
}