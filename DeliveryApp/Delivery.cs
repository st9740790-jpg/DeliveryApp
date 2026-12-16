using DeliveryApp.Payments;
using DeliveryApp.Transports;

namespace DeliveryApp;

public class Delivery
{
    public Order Order { get; }
    public Transport Transport { get; }
    public decimal Cost { get; }

    public Delivery(Order order, Transport transport)
    {
        Order = order;
        Transport = transport;
        Cost = transport.CalculateCost(order);
        transport.Occupy();
    }

    public void Complete(IPayment payment)
    {
        payment.Pay(Cost);
        Transport.Release();
    }
}
