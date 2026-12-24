namespace VehicleRentalSystem;

public class Car : Vehicle
{
    public int NumberOfSeats { get; set; }
    public string FuelType { get; set; }
    public bool IsACAvailable { get; set; }

    public Car(int id, string name, decimal price, int seats, string fuelType, bool ac, string reg)
        : base(id, name, price)
    {
        NumberOfSeats = seats;
        FuelType = fuelType;
        IsACAvailable = ac;
        RegistrationNumber = reg;
    }

    public override decimal CalculateRental(int days) => base.CalculateRental(days) + 500m;

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine($"Type: Car | Seats: {NumberOfSeats} | Fuel: {FuelType} | AC: {(IsACAvailable ? "Yes" : "No")}");
    }

    public void OpenBoot() => Console.WriteLine("Car boot opened.");
}
