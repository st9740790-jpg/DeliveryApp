namespace DeliveryApp.Payments;

public class CardPayment : IPayment
{
    public void Pay(decimal amount) => Console.WriteLine($"Оплата карткою: {amount:0.00} грн.");
}
