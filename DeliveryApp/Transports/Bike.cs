namespace DeliveryApp.Transports;

public class Bike : Transport
{
    private const decimal MaxDistance = 10;

    public Bike() : base("Велосипед", 10) { }

    public override decimal CalculateCost(Order order) => 20 + 5 * order.Distance;

    public override bool CanTake(Order order) => base.CanTake(order) && order.Distance <= MaxDistance;
}
