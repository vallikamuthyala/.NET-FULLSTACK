namespace VehicleRentalSystem;

public class Bike : Vehicle
{
    public int EngineCapacity { get; set; }
    public bool HelmetAvailable { get; set; }
    public decimal Mileage { get; set; }

    public Bike(int id, string name, decimal price, int cc, bool helmet, decimal mileage, string reg)
        : base(id, name, price)
    {
        EngineCapacity = cc;
        HelmetAvailable = helmet;
        Mileage = mileage;
        RegistrationNumber = reg;
    }

    public override decimal CalculateRental(int days) => base.CalculateRental(days) + 100m;

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine($"Type: Bike | Engine: {EngineCapacity}cc | Helmet: {(HelmetAvailable ? "Yes" : "No")} | Mileage: {Mileage} km/l");
    }

    public void StartBike() => Console.WriteLine("Bike started.");
}
