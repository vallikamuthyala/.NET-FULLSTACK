namespace VehicleRentalSystem;

public class Vehicle
{
    private static int nextVehicleId = 100;
    private decimal rentalPricePerDay;
    private string customerPin = "";

    // Instance fields
    protected int vehicleId;
    protected string vehicleName;
    protected string registrationNumber = "";
    protected bool isAvailable;

    // Shared fields
    public static string companyName;
    public static int totalVehicles;
    public static int totalBookings;
    public static decimal totalRevenue;

    public const decimal GST_RATE = 18m;
    public const int MAX_RENTAL_DAYS = 30;

    public readonly DateTime registrationDate;

    static Vehicle()
    {
        companyName = "Valli Vehicle Rentals";
        totalVehicles = 0;
        totalBookings = 0;
        totalRevenue = 0m;
        Console.WriteLine("[Static constructor] Vehicle class initialized once.");
    }

    public Vehicle() : this(++nextVehicleId, "General Vehicle", 500m)
    {
        Console.WriteLine("[Constructor] Vehicle() completed.");
    }

    public Vehicle(int vehicleId, string vehicleName) : this(vehicleId, vehicleName, 500m)
    {
        Console.WriteLine("[Constructor] Vehicle(id, name) completed.");
    }

    public Vehicle(int vehicleId, string vehicleName, decimal rentalPricePerDay)
    {
        this.vehicleId = vehicleId;
        this.vehicleName = vehicleName;
        RentalPricePerDay = rentalPricePerDay;
        this.isAvailable = true;
        this.registrationDate = DateTime.Now;
        this.registrationNumber = $"REG{vehicleId}";
        totalVehicles++;
        if (vehicleId > nextVehicleId) nextVehicleId = vehicleId;
        Console.WriteLine($"[Constructor] Vehicle {vehicleId} initialized.");
    }

    public Vehicle(Vehicle source) : this(++nextVehicleId, source.vehicleName + " (Copy)", source.RentalPricePerDay)
    {
        VehicleColor = source.VehicleColor;
        RegistrationNumber = $"COPY{vehicleId}";
        Console.WriteLine("[Constructor] Copy constructor completed with a new ID.");
    }

    public int VehicleId => vehicleId;
    public string VehicleName { get => vehicleName; set => vehicleName = value; }
    public string VehicleColor { get; set; } = "Not specified";
    public string RegistrationNumber { get => registrationNumber; init => registrationNumber = value; }

    public decimal RentalPricePerDay
    {
        get => rentalPricePerDay;
        set
        {
            if (value <= 0)
                Console.WriteLine("Invalid rental price. Price must be greater than zero.");
            else
                rentalPricePerDay = value;
        }
    }

    public int RentalDays { get; set; } = 1;
    public decimal TotalRentalAmount => RentalPricePerDay * RentalDays;
    public decimal GSTAmount => TotalRentalAmount * GST_RATE / 100m;
    public bool IsAvailable => isAvailable;

    // Write-only property: PIN is validated but never exposed or printed.
    public string CustomerPin
    {
        set
        {
            if (value.Length == 4 && value.All(char.IsDigit))
                customerPin = value;
            else
                Console.WriteLine("PIN must contain exactly four digits.");
        }
    }

    public virtual decimal CalculateRental(int days) => RentalPricePerDay * days;

    public virtual void DisplayVehicleDetails()
    {
        Console.WriteLine($"ID: {VehicleId} | Name: {VehicleName} | Registration: {RegistrationNumber}");
        Console.WriteLine($"Daily rent: Rs. {RentalPricePerDay:N2} | Available: {(isAvailable ? "Yes" : "No")}");
        Console.WriteLine($"Color: {VehicleColor} | Registered: {registrationDate:g}");
    }

    public bool RentVehicle()
    {
        if (!isAvailable) return false;
        isAvailable = false;
        return true;
    }

    public void ReturnVehicle() => isAvailable = true;

    public decimal CalculateRentalAmount(int days) => CalculateRental(days);

    public void UpdateRentalPrice(decimal price) => RentalPricePerDay = price;

    public static void DisplayCompanyDetails()
    {
        Console.WriteLine($"\nCompany: {companyName}");
        Console.WriteLine($"GST rate: {GST_RATE}% | Maximum rental days: {MAX_RENTAL_DAYS}");
    }

    public static void DisplayStatistics()
    {
        Console.WriteLine($"\nVehicles: {totalVehicles} | Bookings: {totalBookings} | Revenue: Rs. {totalRevenue:N2}");
    }

    public static decimal CalculateGST(decimal amount) => amount * GST_RATE / 100m;
    public static bool ValidateRentalDays(int days) => days >= 1 && days <= MAX_RENTAL_DAYS;
}
