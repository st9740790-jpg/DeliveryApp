namespace DeliveryApp.Transports;

public abstract class Transport
{
    public string Name { get; }
    public decimal MaxWeight { get; }
    public bool IsFree { get; private set; } = true;

    protected Transport(string name, decimal maxWeight)
    {
        Name = name;
        MaxWeight = maxWeight;
    }

    public abstract decimal CalculateCost(Order order);

    public virtual bool CanTake(Order order) => order.Weight <= MaxWeight;

    public void Occupy() => IsFree = false;

    public void Release() => IsFree = true;

    public override string ToString() => $"{Name}: до {MaxWeight} кг, {(IsFree ? "вільно" : "зайнято")}";
}
