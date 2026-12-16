namespace DeliveryApp.Transports;

public class Truck : Transport
{
    public Truck() : base("Вантажівка", 5000) { }

    public override decimal CalculateCost(Order order) => 200 + 15 * order.Distance + 0.5m * order.Weight;
}
