namespace DeliveryApp.Payments;

public class CashPayment : IPayment
{
    public void Pay(decimal amount) => Console.WriteLine($"Оплата готівкою: {amount:0.00} грн.");
}
