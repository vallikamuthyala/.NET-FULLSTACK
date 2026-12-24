namespace VehicleRentalSystem;

public class RentalService
{
    private readonly List<Vehicle> vehicles;
    private readonly List<Rental> rentals;
    private int nextBookingId = 1000;

    public RentalService(List<Vehicle> vehicles, List<Rental> rentals)
    {
        this.vehicles = vehicles;
        this.rentals = rentals;
    }

    // Overloading by number of parameters
    public decimal CalculateBill(decimal price) => price;
    public decimal CalculateBill(decimal price, int days) => price * days;
    public decimal CalculateBill(decimal price, int days, decimal discount)
    {
        decimal subtotal = price * days;
        return subtotal - subtotal * discount / 100m;
    }

    // Overloading by parameter data type
    public Vehicle? SearchVehicle(int vehicleId) => vehicles.FirstOrDefault(v => v.VehicleId == vehicleId);
    public Vehicle? SearchVehicle(string vehicleName) =>
        vehicles.FirstOrDefault(v => v.VehicleName.Contains(vehicleName, StringComparison.OrdinalIgnoreCase));
    public List<Vehicle> SearchVehicle(decimal maximumRentalPrice) =>
        vehicles.Where(v => v.RentalPricePerDay <= maximumRentalPrice).ToList();

    // Overloading by parameter order
    public void DisplayBooking(int bookingId, string customerName) =>
        Console.WriteLine($"Booking #{bookingId} belongs to {customerName}.");
    public void DisplayBooking(string customerName, int bookingId) =>
        Console.WriteLine($"Customer {customerName}, booking number {bookingId}.");

    // Static method overloading
    public static void ShowServiceMessage() => Console.WriteLine("Welcome to Vehicle Rental Service.");
    public static void ShowServiceMessage(string message) => Console.WriteLine(message);

    public static decimal CalculateTotalAdditionalCharges(params decimal[] charges) => charges.Sum();

    public bool BookVehicle(Vehicle vehicle, Customer customer, int rentalDays = 1,
        bool insuranceRequired = false, decimal discountPercentage = 0m)
    {
        if (!Vehicle.ValidateRentalDays(rentalDays))
        {
            Console.WriteLine($"Rental days must be between 1 and {Vehicle.MAX_RENTAL_DAYS}.");
            return false;
        }
        if (discountPercentage < 0 || discountPercentage > 100)
        {
            Console.WriteLine("Discount must be between 0 and 100.");
            return false;
        }
        if (!vehicle.RentVehicle())
        {
            Console.WriteLine("This vehicle is already rented.");
            return false;
        }

        var config = RentalConfiguration.Create();
        decimal extras = insuranceRequired ? config.DefaultInsuranceCharge : 0m;
        var rental = new Rental(++nextBookingId, vehicle, customer, rentalDays, discountPercentage, extras);
        rentals.Add(rental);
        Vehicle.totalBookings++;
        Vehicle.totalRevenue += rental.FinalAmount;
        rental.DisplayInvoice();
        return true;
    }

    public bool ReturnVehicle(int vehicleId)
    {
        Vehicle? vehicle = SearchVehicle(vehicleId);
        if (vehicle == null) { Console.WriteLine("Vehicle not found."); return false; }
        if (vehicle.IsAvailable) { Console.WriteLine("Vehicle is already available."); return false; }
        vehicle.ReturnVehicle();
        Console.WriteLine($"{vehicle.VehicleName} returned successfully.");
        return true;
    }

    public void DisplayAllVehicles()
    {
        if (vehicles.Count == 0) { Console.WriteLine("No vehicles registered."); return; }
        foreach (Vehicle v in vehicles) { Console.WriteLine("--------------------------------"); v.DisplayVehicleDetails(); }
    }

    public void DisplayAvailableVehicles()
    {
        var available = vehicles.Where(v => v.IsAvailable).ToList();
        if (available.Count == 0) { Console.WriteLine("No vehicles currently available."); return; }
        foreach (Vehicle v in available) { Console.WriteLine("--------------------------------"); v.DisplayVehicleDetails(); }
    }

    public void DisplayHistory()
    {
        if (rentals.Count == 0) { Console.WriteLine("No booking history yet."); return; }
        foreach (Rental rental in rentals)
        {
            Console.WriteLine($"Booking {rental.BookingId} | {rental.Customer.CustomerName} | " +
                $"{rental.Vehicle.VehicleName} | {rental.RentalDays} day(s) | Rs. {rental.FinalAmount:N2}");
        }
    }

    public void AddVehicle(Vehicle vehicle) => vehicles.Add(vehicle);

    public void RunConceptDemonstrations()
    {
        Console.WriteLine("\n--- METHOD PARAMETERS ---");
        CalculateRentalBill(1000m, 5, out decimal baseAmount, out decimal gst, out decimal finalAmount);
        Console.WriteLine($"out: Base Rs.{baseAmount:N2}, GST Rs.{gst:N2}, Final Rs.{finalAmount:N2}");

        decimal price = 750m;
        DisplayRentalPrice(in price);

        Customer.RegisterCustomer(customerName: "Anita", email: "anita@example.com",
            phoneNumber: "9876543210", age: 22, city: "Vijayawada").Display();
        Customer.RegisterCustomer(city: "Gudlavalleru", age: 21, phoneNumber: "9000000000",
            email: "demo@example.com", customerName: "Demo Customer").Display();

        Console.WriteLine($"params (0): {CalculateTotalAdditionalCharges()}");
        Console.WriteLine($"params (2): {CalculateTotalAdditionalCharges(100m, 500m)}");
        Console.WriteLine($"params (3): {CalculateTotalAdditionalCharges(100m, 500m, 200m)}");
        Console.WriteLine($"params (5): {CalculateTotalAdditionalCharges(100m, 500m, 200m, 50m, 75m)}");

        Console.WriteLine("\n--- METHOD OVERLOADING ---");
        Console.WriteLine($"Bill overloads: {CalculateBill(1000m)}, {CalculateBill(1000m, 3)}, {CalculateBill(1000m, 3, 10m)}");
        Console.WriteLine($"Search by ID: {SearchVehicle(101)?.VehicleName ?? "Not found"}");
        Console.WriteLine($"Search by name: {SearchVehicle("Honda")?.VehicleName ?? "Not found"}");
        Console.WriteLine($"Search under Rs.1000: {SearchVehicle(1000m).Count} vehicle(s)");
        DisplayBooking(1001, "Ravi");
        DisplayBooking("Ravi", 1001);
        ShowServiceMessage();
        ShowServiceMessage("Static overloaded method with a string argument.");

        Console.WriteLine("\n--- TYPE CASTING ---");
        byte b = 10; int bi = b;
        int number = 25; long nl = number; double nd = number;
        char letter = 'A'; int code = letter;
        Console.WriteLine($"Implicit: byte {b}->int {bi}; int {number}->long {nl}; int->double {nd}; char {letter}->int {code}");
        double d = 25.9; int di = (int)d;
        decimal money = 99.95m; int mi = (int)money;
        long big = 12345L; int small = (int)big;
        int ascii = 66; char ch = (char)ascii;
        Console.WriteLine($"Explicit: double {d}->int {di}; decimal {money}->int {mi}; long {big}->int {small}; int {ascii}->char {ch}");

        Console.WriteLine("\n--- UPCASTING / DOWNCASTING / OVERRIDING ---");
        Vehicle[] polymorphicVehicles = { new Car(901, "Demo Car", 1500m, 5, "Petrol", true, "DEMO901"),
            new Bike(902, "Demo Bike", 500m, 150, true, 45m, "DEMO902"),
            new Truck(903, "Demo Truck", 3000m, 10m, 10, 12m, "DEMO903") };
        foreach (Vehicle v in polymorphicVehicles)
        {
            v.DisplayVehicleDetails(); // runtime dispatch
            Console.WriteLine($"Two-day overridden rental: Rs. {v.CalculateRental(2):N2}");
            if (v is Car car) car.OpenBoot();
            else if (v is Bike bike) bike.StartBike();
            else if (v is Truck truck) truck.LoadGoods();
        }

        Console.WriteLine("\n--- CONSTRUCTORS / PROPERTIES ---");
        Vehicle plain = new Vehicle();
        Vehicle copy = new Vehicle(plain);
        copy.CustomerPin = "1234"; // write-only; PIN is never displayed
        Console.WriteLine($"Original ID: {plain.VehicleId}; Copy ID: {copy.VehicleId}");
        Console.WriteLine($"Instance values are separate; static totalVehicles is shared: {Vehicle.totalVehicles}");
        Vehicle.DisplayCompanyDetails();
    }

    public static void CalculateRentalBill(decimal price, int days,
        out decimal baseAmount, out decimal gstAmount, out decimal finalAmount)
    {
        baseAmount = price * days;
        gstAmount = baseAmount * Vehicle.GST_RATE / 100m;
        finalAmount = baseAmount + gstAmount;
    }

    public static void DisplayRentalPrice(in decimal price)
    {
        Console.WriteLine($"in parameter rental price: Rs. {price:N2}");
        // price = 100m; // Not allowed: an in parameter cannot be reassigned.
    }
}
