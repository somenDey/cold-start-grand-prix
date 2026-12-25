namespace CSharpCar;

public record OrderLine(string Product, int Quantity, int UnitPence);

public static class Lap
{
    public static long TotalFor(string product, IEnumerable<OrderLine> lines)
    {
        long total = 0;

        foreach (OrderLine line in lines)
        {
            if (line.Product == product)
            {
                total += (long)line.Quantity * line.UnitPence;
            }
        }

        return total;
    }
}
