using CSharpCar;

namespace CSharpCar.Tests;

public class LapTests
{
    [Fact]
    public void TotalFor_adds_up_only_the_chosen_product()
    {
        OrderLine[] lines =
        [
            new("tyre", 2, 1999),
            new("helmet", 1, 5000),
            new("tyre", 1, 2050),
        ];

        long total = Lap.TotalFor("tyre", lines);

        Assert.Equal(6048, total);
    }
}
