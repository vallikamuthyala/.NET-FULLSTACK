using CourierManagement.Models;
using CourierManagement.Services;
using CourierManagement.Interfaces;
using CourierManagement.Exceptions;

namespace CourierManagementSystem;

class Program
{
    static ShipmentService shipmentService = new ShipmentService();

    static DeliveryService deliveryService = new DeliveryService();

    static int customerIdCounter = 100;

    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine("       COURIER AND LOGISTICS SYSTEM");
            Console.WriteLine("==========================================");

            Console.WriteLine("1. Register Customer");
            Console.WriteLine("2. Book Domestic Shipment");
            Console.WriteLine("3. Book International Shipment");
            Console.WriteLine("4. Book Express Shipment");
            Console.WriteLine("5. Display All Shipments");
            Console.WriteLine("6. Track Shipment");
            Console.WriteLine("7. Calculate Delivery Charges");
            Console.WriteLine("8. Calculate Package Dimensions");
            Console.WriteLine("9. Update Delivery Status");
            Console.WriteLine("10. Cancel Shipment");
            Console.WriteLine("11. Display Shipment Statistics");
            Console.WriteLine("12. Exit");

            Console.Write("\nEnter your choice: ");

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        RegisterCustomer();
                        break;

                    case "2":
                        BookDomesticShipment();
                        break;

                    case "3":
                        BookInternationalShipment();
                        break;

                    case "4":
                        BookExpressShipment();
                        break;

                    case "5":
                        shipmentService.DisplayAllShipments();
                        break;

                    case "6":
                        TrackShipment();
                        break;

                    case "7":
                        CalculateDeliveryCharges();
                        break;

                    case "8":
                        CalculatePackageDimensions();
                        break;

                    case "9":
                        UpdateDeliveryStatus();
                        break;

                    case "10":
                        CancelShipment();
                        break;

                    case "11":
                        DisplayStatistics();
                        break;

                    case "12":
                        Console.WriteLine("Thank you for using Courier Management System!");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please select 1 to 12.");
                        break;
                }
            }
            catch (InvalidWeightException ex)
            {
                Console.WriteLine("\nInvalidWeightException: " + ex.Message);
            }
            catch (ShipmentNotFoundException ex)
            {
                Console.WriteLine("\nShipmentNotFoundException: " + ex.Message);
            }
            catch (InvalidDestinationException ex)
            {
                Console.WriteLine("\nInvalidDestinationException: " + ex.Message);
            }
            catch (DeliveryLimitExceededException ex)
            {
                Console.WriteLine("\nDeliveryLimitExceededException: " + ex.Message);
            }
            catch (FormatException)
            {
                Console.WriteLine("\nPlease enter a valid number.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("\nInvalid input: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError: " + ex.Message);
            }

            if (running)
            {
                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }
    }

    // ==========================================
    // 1. REGISTER CUSTOMER
    // ==========================================

    static void RegisterCustomer()
    {
        Console.WriteLine("\n--- CUSTOMER REGISTRATION ---");

        Console.Write("Enter Customer Name: ");
        string name = ReadRequiredText();

        Console.Write("Enter Email: ");
        string email = ReadRequiredText();

        Console.Write("Enter Phone Number: ");
        string phone = ReadRequiredText();

        Console.Write("Enter Address: ");
        string address = ReadRequiredText();

        Customer customer = new Customer(
            "C" + (++customerIdCounter),
            name,
            email,
            phone,
            address
        );

        shipmentService.RegisterCustomer(customer);

        Console.WriteLine("\nCustomer Details:");
        Console.WriteLine(customer);
    }

    // ==========================================
    // 2. BOOK DOMESTIC SHIPMENT
    // ==========================================

    static void BookDomesticShipment()
    {
        Console.WriteLine("\n--- DOMESTIC SHIPMENT BOOKING ---");

        string id = shipmentService.GenerateShipmentId();

        Console.Write("Sender Name: ");
        string sender = ReadRequiredText();

        Console.Write("Receiver Name: ");
        string receiver = ReadRequiredText();

        Console.Write("Source: ");
        string source = ReadRequiredText();

        Console.Write("Destination: ");
        string destination = ReadRequiredText();

        double weight = ReadWeight();

        Console.Write("Distance in KM: ");
        double distance = ReadPositiveDouble();

        Console.Write("State: ");
        string state = ReadRequiredText();

        DomesticShipment shipment = new DomesticShipment(
            id,
            sender,
            receiver,
            source,
            destination,
            weight,
            DateTime.Now,
            "Booked",
            distance,
            state
        );

        shipmentService.AddShipment(shipment);

        decimal charge = shipment.CalculateDeliveryCharge();

        deliveryService.DisplayInvoice(charge, 0, 0);

        shipment.DisplayShipmentDetails();

        Console.WriteLine("\nDomestic Shipment Booked Successfully!");
    }

    // ==========================================
    // 3. BOOK INTERNATIONAL SHIPMENT
    // ==========================================

    static void BookInternationalShipment()
    {
        Console.WriteLine("\n--- INTERNATIONAL SHIPMENT BOOKING ---");

        string id = shipmentService.GenerateShipmentId();

        Console.Write("Sender Name: ");
        string sender = ReadRequiredText();

        Console.Write("Receiver Name: ");
        string receiver = ReadRequiredText();

        Console.Write("Source: ");
        string source = ReadRequiredText();

        Console.Write("Destination: ");
        string destination = ReadRequiredText();

        double weight = ReadWeight();

        Console.Write("Destination Country: ");
        string country = ReadRequiredText();

        Console.Write("Customs Charge: ");
        decimal customs = ReadPositiveDecimal();

        Console.Write("International Charge Per KG: ");
        decimal internationalCharge = ReadPositiveDecimal();

        InternationalShipment shipment = new InternationalShipment(
            id,
            sender,
            receiver,
            source,
            destination,
            weight,
            DateTime.Now,
            "Booked",
            country,
            customs,
            internationalCharge
        );

        shipmentService.AddShipment(shipment);

        decimal charge = shipment.CalculateDeliveryCharge();

        decimal insurance = shipment.CalculateInsurance();

        deliveryService.DisplayInvoice(charge, insurance, customs);

        shipment.DisplayShipmentDetails();

        Console.WriteLine("\nInternational Shipment Booked Successfully!");
    }

    // ==========================================
    // 4. BOOK EXPRESS SHIPMENT
    // ==========================================

    static void BookExpressShipment()
    {
        Console.WriteLine("\n--- EXPRESS SHIPMENT BOOKING ---");

        string id = shipmentService.GenerateShipmentId();

        Console.Write("Sender Name: ");
        string sender = ReadRequiredText();

        Console.Write("Receiver Name: ");
        string receiver = ReadRequiredText();

        Console.Write("Source: ");
        string source = ReadRequiredText();

        Console.Write("Destination: ");
        string destination = ReadRequiredText();

        double weight = ReadWeight();

        Console.Write("Distance in KM: ");
        double distance = ReadPositiveDouble();

        Console.Write("State: ");
        string state = ReadRequiredText();

        Console.Write("Priority Level (1-5): ");
        int priority = ReadInteger();

        if (priority < 1 || priority > 5)
            throw new ArgumentException("Priority must be between 1 and 5.");

        Console.Write("Expected Delivery Hours: ");
        int hours = ReadInteger();

        if (hours <= 0)
            throw new ArgumentException("Delivery hours must be positive.");

        ExpressShipment shipment = new ExpressShipment(
            id,
            sender,
            receiver,
            source,
            destination,
            weight,
            DateTime.Now,
            "Booked",
            distance,
            state,
            priority,
            hours
        );

        shipmentService.AddShipment(shipment);

        decimal charge = shipment.CalculateDeliveryCharge();

        deliveryService.DisplayInvoice(charge, 0, 0);

        shipment.DisplayShipmentDetails();

        Console.WriteLine("\nExpress Shipment Booked Successfully!");
    }

    // ==========================================
    // 5. DISPLAY SHIPMENTS
    // ==========================================

    // This option is handled directly in the menu.

    // ==========================================
    // 6. TRACK SHIPMENT
    // ==========================================

    static void TrackShipment()
    {
        Console.WriteLine("\n--- TRACK SHIPMENT ---");

        Console.Write("Enter Shipment ID: ");

        string id = ReadRequiredText();

        Shipment shipment = shipmentService.FindShipment(id);

        TrackingDetails tracking = new TrackingDetails(
            shipment.ShipmentId,
            shipment.Destination,
            shipment.DeliveryStatus,
            DateTime.Now
        );

        Console.WriteLine("\nTracking Information:");
        Console.WriteLine(tracking.ToString());

        if (shipment is ITrackable trackable)
        {
            trackable.TrackShipment();
        }
        else
        {
            Console.WriteLine("Current Location: " + shipment.Source);
        }
    }

    // ==========================================
    // 7. CALCULATE DELIVERY CHARGES
    // ==========================================

    static void CalculateDeliveryCharges()
    {
        Console.WriteLine("\n--- DELIVERY CHARGE CALCULATION ---");

        Console.Write("Enter Weight: ");
        double weight = ReadWeight();

        Console.Write("Enter Distance: ");
        double distance = ReadPositiveDouble();

        Console.Write("Enter Insurance Charge: ");
        decimal insurance = ReadPositiveDecimal();

        decimal charge1 = shipmentService.CalculateCharge(weight);

        decimal charge2 = shipmentService.CalculateCharge(
            weight,
            distance
        );

        decimal charge3 = shipmentService.CalculateCharge(
            weight,
            distance,
            insurance
        );

        Console.WriteLine("\nMethod Overloading Results:");

        Console.WriteLine("Charge 1: Rs. " + charge1);

        Console.WriteLine("Charge 2: Rs. " + charge2);

        Console.WriteLine("Charge 3: Rs. " + charge3);
    }

    // ==========================================
    // 8. PACKAGE DIMENSIONS
    // ==========================================

    static void CalculatePackageDimensions()
    {
        Console.WriteLine("\n--- PACKAGE DIMENSIONS ---");

        Console.Write("Enter Length: ");
        double length = ReadPositiveDouble();

        Console.Write("Enter Width: ");
        double width = ReadPositiveDouble();

        Console.Write("Enter Height: ");
        double height = ReadPositiveDouble();

        PackageDimensions package1 =
            new PackageDimensions(length, width, height);

        Console.WriteLine("\nOriginal Package:");

        package1.DisplayDimensions();

        // Demonstrate struct copying
        PackageDimensions package2 = package1;

        package2.Length = package2.Length + 10;

        Console.WriteLine("\nCopied Package:");

        package2.DisplayDimensions();

        Console.WriteLine("\nOriginal Package Length: " + package1.Length);

        Console.WriteLine("Copied Package Length: " + package2.Length);
    }

    // ==========================================
    // 9. UPDATE DELIVERY STATUS
    // ==========================================

    static void UpdateDeliveryStatus()
    {
        Console.WriteLine("\n--- UPDATE DELIVERY STATUS ---");

        Console.Write("Enter Shipment ID: ");

        string id = ReadRequiredText();

        Console.WriteLine("\nAvailable Statuses:");

        Console.WriteLine("1. Booked");
        Console.WriteLine("2. In Transit");
        Console.WriteLine("3. Out for Delivery");
        Console.WriteLine("4. Delivered");
        Console.WriteLine("5. Cancelled");

        Console.Write("Enter Status Choice: ");

        string choice = Console.ReadLine() ?? "";

        string status = choice switch
        {
            "1" => "Booked",
            "2" => "In Transit",
            "3" => "Out for Delivery",
            "4" => "Delivered",
            "5" => "Cancelled",
            _ => throw new ArgumentException("Invalid status choice.")
        };

        shipmentService.UpdateShipmentStatus(id, status);
    }

    // ==========================================
    // 10. CANCEL SHIPMENT
    // ==========================================

    static void CancelShipment()
    {
        Console.WriteLine("\n--- CANCEL SHIPMENT ---");

        Console.Write("Enter Shipment ID: ");

        string id = ReadRequiredText();

        shipmentService.CancelShipment(id);
    }

    // ==========================================
    // 11. DISPLAY STATISTICS
    // ==========================================

    static void DisplayStatistics()
    {
        Console.WriteLine("\n--- SHIPMENT STATISTICS ---");

        var statistics = shipmentService.GetShipmentStatistics();

        Console.WriteLine("Total Shipments: " +
            statistics.TotalShipments);

        Console.WriteLine("Delivered Shipments: " +
            statistics.DeliveredShipments);

        Console.WriteLine("Pending Shipments: " +
            statistics.PendingShipments);

        Console.WriteLine("Cancelled Shipments: " +
            statistics.CancelledShipments);

        // Tuple deconstruction
        var (total, delivered, pending, cancelled) = statistics;

        Console.WriteLine("\nTuple Deconstruction:");

        Console.WriteLine(
            $"Total: {total}, Delivered: {delivered}, " +
            $"Pending: {pending}, Cancelled: {cancelled}"
        );
    }

    // ==========================================
    // INPUT VALIDATION METHODS
    // ==========================================

    static string ReadRequiredText()
    {
        string? value = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("This field cannot be empty.");
        }

        return value.Trim();
    }

    static double ReadWeight()
    {
        Console.Write("Package Weight (KG): ");

        double weight = double.Parse(Console.ReadLine()!);

        if (weight <= 0 || weight > 50)
        {
            throw new InvalidWeightException(
                "Package weight must be greater than 0 and not exceed 50 kg."
            );
        }

        return weight;
    }

    static double ReadPositiveDouble()
    {
        double value = double.Parse(Console.ReadLine()!);

        if (value <= 0)
        {
            throw new ArgumentException("Enter a value greater than zero.");
        }

        return value;
    }

    static decimal ReadPositiveDecimal()
    {
        decimal value = decimal.Parse(Console.ReadLine()!);

        if (value < 0)
        {
            throw new ArgumentException("Value cannot be negative.");
        }

        return value;
    }

    static int ReadInteger()
    {
        return int.Parse(Console.ReadLine()!);
    }
}