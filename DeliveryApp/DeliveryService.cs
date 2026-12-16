using DeliveryApp.Payments;
using DeliveryApp.Transports;

namespace DeliveryApp;

public class DeliveryService
{
    private readonly List<Transport> _transports = new();
    private readonly List<Order> _waiting = new();
    private readonly List<Delivery> _active = new();
    private readonly List<Delivery> _history = new();

    public void AddTransport(Transport transport) => _transports.Add(transport);

    public void AddOrder(Order order) => _waiting.Add(order);

    public void ShowCosts(Order order)
    {
        Console.WriteLine($"Вартість для {order}:");

        foreach (Transport transport in _transports.Where(t => t.CanTake(order)))
            Console.WriteLine($"  {transport.Name}: {transport.CalculateCost(order):0.00} грн");
    }

    public void AssignOrder(int number, Transport transport)
    {
        Order? order = _waiting.Find(o => o.Number == number);

        if (order == null)
            Console.WriteLine($"Помилка: замовлення №{number} не очікує на доставку.");
        else if (!transport.CanTake(order))
            Console.WriteLine($"Помилка: {transport.Name} не може взяти замовлення №{number}.");
        else if (!transport.IsFree)
            Console.WriteLine($"Помилка: {transport.Name} зараз зайнятий.");
        else
        {
            var delivery = new Delivery(order, transport);
            _waiting.Remove(order);
            _active.Add(delivery);
            Console.WriteLine($"Замовлення №{number} призначено: {transport.Name}, {delivery.Cost:0.00} грн.");
        }
    }

    public void DeliverOrder(int number, IPayment payment)
    {
        Delivery? delivery = _active.Find(d => d.Order.Number == number);

        if (delivery == null)
        {
            Console.WriteLine($"Помилка: замовлення №{number} зараз не в дорозі.");
            return;
        }

        delivery.Complete(payment);
        _active.Remove(delivery);
        _history.Add(delivery);
    }

    public void ShowActiveOrders()
    {
        foreach (Delivery delivery in _active)
            Console.WriteLine($"{delivery.Order}: везе {delivery.Transport.Name}");

        foreach (Order order in _waiting)
            Console.WriteLine($"{order}: очікує");
    }

    public void ShowTransports() => _transports.ForEach(Console.WriteLine);

    public void ShowHistory()
    {
        foreach (Delivery delivery in _history)
            Console.WriteLine($"{delivery.Order}: {delivery.Transport.Name}, {delivery.Cost:0.00} грн");

        Console.WriteLine($"Усього зароблено: {_history.Sum(d => d.Cost):0.00} грн");
    }
}
