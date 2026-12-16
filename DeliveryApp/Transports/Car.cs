namespace DeliveryApp.Transports;

public class Car : Transport
{
    public Car() : base("Автомобіль", 300) { }

    public override decimal CalculateCost(Order order) => 50 + 8 * order.Distance + order.Weight;
}
