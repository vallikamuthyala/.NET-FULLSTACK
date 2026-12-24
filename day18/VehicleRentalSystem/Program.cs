namespace VehicleRentalSystem;

internal class Program
{
    private static void Main()
    {
        var vehicles = new List<Vehicle>
        {
            new Car(101, "Hyundai Creta", 1500m, 5, "Petrol", true, "AP39AB1234") { VehicleColor = "White" },
            new Car(102, "Maruti Swift", 1200m, 5, "Petrol", false, "AP39CD5678") { VehicleColor = "Red" },
            new Bike(201, "Honda Activa", 500m, 110, true, 45m, "AP39EF1111") { VehicleColor = "Blue" },
            new Bike(202, "Royal Enfield", 800m, 350, true, 35m, "AP39GH2222") { VehicleColor = "Black" },
            new Truck(301, "Tata Truck", 3000m, 10m, 10, 12m, "AP39IJ3333") { VehicleColor = "Yellow" },
            new Truck(302, "Ashok Leyland", 3500m, 12m, 12, 15m, "AP39KL4444") { VehicleColor = "White" }
        };

        var rentals = new List<Rental>();
        var service = new RentalService(vehicles, rentals);
        var customers = new List<Customer>();

        Console.WriteLine("========================================");
        Console.WriteLine($"   {Vehicle.companyName.ToUpper()}");
        Console.WriteLine("========================================");
        service.RunConceptDemonstrations();

        bool running = true;
        while (running)
        {
            Console.WriteLine("\n========== VEHICLE RENTAL MANAGEMENT ==========");
            Console.WriteLine("1. Add Vehicle");
            Console.WriteLine("2. Display All Vehicles");
            Console.WriteLine("3. Display Available Vehicles");
            Console.WriteLine("4. Register Customer");
            Console.WriteLine("5. Search Vehicle");
            Console.WriteLine("6. Book Vehicle");
            Console.WriteLine("7. Return Vehicle");
            Console.WriteLine("8. Calculate Rental Bill");
            Console.WriteLine("9. Display Booking History");
            Console.WriteLine("10. Display Company Statistics");
            Console.WriteLine("11. Exit");
            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Please enter a valid menu number.");
                continue;
            }

            switch (choice)
            {
                case 1: AddVehicle(service); break;
                case 2: service.DisplayAllVehicles(); break;
                case 3: service.DisplayAvailableVehicles(); break;
                case 4: customers.Add(RegisterCustomerFromInput()); Console.WriteLine("Customer registered."); break;
                case 5: SearchVehicle(service); break;
                case 6: BookVehicle(service, customers); break;
                case 7:
                    int returnId = ReadInt("Enter vehicle ID to return: ");
                    service.ReturnVehicle(returnId);
                    break;
                case 8: CalculateBillFromInput(); break;
                case 9: service.DisplayHistory(); break;
                case 10: Vehicle.DisplayCompanyDetails(); Vehicle.DisplayStatistics(); break;
                case 11: running = false; Console.WriteLine("Thank you for using our service!"); break;
                default: Console.WriteLine("Choose an option from 1 to 11."); break;
            }
        }
    }

    private static void AddVehicle(RentalService service)
    {
        Console.WriteLine("Choose type: 1.Car  2.Bike  3.Truck");
        int type = ReadInt("Type: ");
        int id = ReadInt("Vehicle ID: ");
        string name = ReadText("Vehicle name: ");
        decimal price = ReadDecimal("Rental price per day: ");
        string reg = ReadText("Registration number: ");

        Vehicle? vehicle = type switch
        {
            1 => new Car(id, name, price, ReadInt("Number of seats: "), ReadText("Fuel type: "),
                ReadYesNo("AC available (y/n): "), reg),
            2 => new Bike(id, name, price, ReadInt("Engine capacity (cc): "), ReadYesNo("Helmet available (y/n): "),
                ReadDecimal("Mileage: "), reg),
            3 => new Truck(id, name, price, ReadDecimal("Loading capacity (tons): "), ReadInt("Number of wheels: "),
                ReadDecimal("Maximum load (tons): "), reg),
            _ => null
        };
        if (vehicle == null) { Console.WriteLine("Invalid vehicle type."); return; }
        service.AddVehicle(vehicle);
        Console.WriteLine("Vehicle added successfully.");
    }

    private static Customer RegisterCustomerFromInput()
    {
        string name = ReadText("Customer name: ");
        string email = ReadText("Email: ");
        string phone = ReadText("Phone number: ");
        int age = ReadInt("Age: ");
        string city = ReadText("City: ");
        var customer = Customer.RegisterCustomer(name, email, phone, age, city);
        return customer;
    }

    private static void SearchVehicle(RentalService service)
    {
        int id = ReadInt("Enter vehicle ID: ");
        Vehicle? vehicle = service.SearchVehicle(id);
        if (vehicle == null) Console.WriteLine("Vehicle not found.");
        else vehicle.DisplayVehicleDetails();
    }

    private static void BookVehicle(RentalService service, List<Customer> customers)
    {
        int id = ReadInt("Vehicle ID: ");
        Vehicle? vehicle = service.SearchVehicle(id);
        if (vehicle == null) { Console.WriteLine("Vehicle not found."); return; }

        if (customers.Count == 0)
        {
            Console.WriteLine("No registered customer. Please enter customer details now.");
            customers.Add(RegisterCustomerFromInput());
        }
        Console.WriteLine("Registered customers:");
        for (int i = 0; i < customers.Count; i++) Console.WriteLine($"{i + 1}. {customers[i].CustomerName}");
        int index = ReadInt("Select customer number: ") - 1;
        if (index < 0 || index >= customers.Count) { Console.WriteLine("Invalid customer selection."); return; }

        int days = ReadInt("Rental days (1-30): ");
        bool insurance = ReadYesNo("Insurance required (y/n): ");
        decimal discount = ReadDecimal("Discount percentage (0-100): ");
        service.BookVehicle(vehicle, customers[index], days, insurance, discount);
    }

    private static void CalculateBillFromInput()
    {
        decimal price = ReadDecimal("Daily rental price: ");
        int days = ReadInt("Number of days: ");
        RentalService.CalculateRentalBill(price, days, out decimal baseAmount, out decimal gst, out decimal finalAmount);
        Console.WriteLine($"Base: Rs. {baseAmount:N2} | GST: Rs. {gst:N2} | Final: Rs. {finalAmount:N2}");
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value)) return value;
            Console.WriteLine("Invalid number. Try again.");
        }
    }

    private static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal value)) return value;
            Console.WriteLine("Invalid amount. Try again.");
        }
    }

    private static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? "";
    }

    private static bool ReadYesNo(string prompt)
    {
        Console.Write(prompt);
        string answer = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        return answer == "y" || answer == "yes";
    }
}
