namespace DeliveryApp;

public class Order
{
    public int Number { get; }
    public string Description { get; }
    public decimal Weight { get; }
    public decimal Distance { get; }

    public Order(int number, string description, decimal weight, decimal distance)
    {
        if (weight <= 0 || distance <= 0)
            throw new ArgumentException("Вага і відстань мають бути більшими за нуль.");

        Number = number;
        Description = description;
        Weight = weight;
        Distance = distance;
    }

    public override string ToString() => $"№{Number} \"{Description}\" ({Weight} кг, {Distance} км)";
}
