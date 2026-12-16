using System.Text;
using DeliveryApp.Payments;
using DeliveryApp.Transports;

namespace DeliveryApp;

internal class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var service = new DeliveryService();
        Transport bike = new Bike(), car = new Car(), truck = new Truck();
        service.AddTransport(bike);
        service.AddTransport(car);
        service.AddTransport(truck);

        Title("Замовлення і вартість");
        Order[] orders =
        {
            new Order(1, "Документи", 2, 5),
            new Order(2, "Телевізор", 25, 12),
            new Order(3, "Меблі", 800, 30),
            new Order(4, "Квіти", 3, 8),
            new Order(5, "Холодильник", 90, 4)
        };

        foreach (Order order in orders)
        {
            service.AddOrder(order);
            service.ShowCosts(order);
        }

        try
        {
            new Order(6, "Неправильне", -5, 10);
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"Помилка: {e.Message}");
        }

        Title("Призначення");
        service.AssignOrder(1, bike);
        service.AssignOrder(2, car);
        service.AssignOrder(3, truck);
        service.AssignOrder(4, bike);
        service.AssignOrder(5, bike);
        service.ShowActiveOrders();

        Title("Доставка");
        service.DeliverOrder(1, new CardPayment());
        service.DeliverOrder(2, new CashPayment());
        service.DeliverOrder(4, new CashPayment());
        service.AssignOrder(4, bike);
        service.DeliverOrder(4, new CashPayment());

        Title("Підсумок");
        service.ShowActiveOrders();
        service.ShowHistory();
        service.ShowTransports();
    }

    private static void Title(string text) => Console.WriteLine($"\n===== {text} =====");
}
