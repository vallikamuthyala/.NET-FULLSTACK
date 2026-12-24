namespace VehicleRentalSystem;

public class Truck : Vehicle
{
    public decimal LoadingCapacity { get; set; }
    public int NumberOfWheels { get; set; }
    public decimal MaximumLoad { get; set; }

    public Truck(int id, string name, decimal price, decimal capacity, int wheels, decimal maxLoad, string reg)
        : base(id, name, price)
    {
        LoadingCapacity = capacity;
        NumberOfWheels = wheels;
        MaximumLoad = maxLoad;
        RegistrationNumber = reg;
    }

    public override decimal CalculateRental(int days) => base.CalculateRental(days) + 1000m;

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine($"Type: Truck | Capacity: {LoadingCapacity} tons | Wheels: {NumberOfWheels} | Max load: {MaximumLoad} tons");
    }

    public void LoadGoods() => Console.WriteLine("Goods loading started.");
}
