namespace DeliveryApp.Payments;

public interface IPayment
{
    void Pay(decimal amount);
}
