using CourierManagement.Models;
using CourierManagement.Exceptions;

namespace CourierManagement.Services;

public class ShipmentService
{
    // Arrays to store customers and shipments
    private Customer?[] customers = new Customer?[100];

    private Shipment?[] shipments = new Shipment?[100];

    private int customerCount = 0;

    private int shipmentCount = 0;

    private int shipmentIdCounter = 1000;

    private const int DailyBookingLimit = 20;

    // ==========================================
    // 1. REGISTER CUSTOMER
    // ==========================================

    public void RegisterCustomer(Customer customer)
    {
        if (customerCount >= customers.Length)
        {
            throw new InvalidOperationException(
                "Customer storage is full."
            );
        }

        customers[customerCount] = customer;

        customerCount++;

        Console.WriteLine("Customer registered successfully!");
    }

    // ==========================================
    // 2. DISPLAY CUSTOMERS
    // ==========================================

    public void DisplayCustomers()
    {
        if (customerCount == 0)
        {
            Console.WriteLine("No customers registered.");
            return;
        }

        for (int i = 0; i < customerCount; i++)
        {
            Console.WriteLine(customers[i]);
        }
    }

    // ==========================================
    // 3. GENERATE SHIPMENT ID
    // ==========================================

    public string GenerateShipmentId()
    {
        shipmentIdCounter++;

        return "SH" + shipmentIdCounter;
    }

    // ==========================================
    // 4. ADD SHIPMENT
    // ==========================================

    public void AddShipment(Shipment shipment)
    {
        // Validate package weight
        if (shipment.Weight <= 0 || shipment.Weight > 50)
        {
            throw new InvalidWeightException(
                "Package weight must be greater than 0 and not exceed 50 kg."
            );
        }

        // Validate destination
        if (string.IsNullOrWhiteSpace(shipment.Destination) ||
            shipment.Source.Trim().Equals(
                shipment.Destination.Trim(),
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDestinationException(
                "Please provide a valid shipment destination."
            );
        }

        // Check storage capacity
        if (shipmentCount >= shipments.Length)
        {
            throw new InvalidOperationException(
                "Shipment storage is full."
            );
        }

        // Check daily booking limit
        int todayBookings = 0;

        for (int i = 0; i < shipmentCount; i++)
        {
            if (shipments[i]!.BookingDate.Date == DateTime.Today)
            {
                todayBookings++;
            }
        }

        if (todayBookings >= DailyBookingLimit)
        {
            throw new DeliveryLimitExceededException(
                "Daily shipment booking limit exceeded."
            );
        }

        // Store shipment
        shipments[shipmentCount] = shipment;

        shipmentCount++;

        Console.WriteLine("Shipment added successfully!");
    }

    // ==========================================
    // 5. DISPLAY ALL SHIPMENTS
    // ==========================================

    public void DisplayAllShipments()
    {
        if (shipmentCount == 0)
        {
            Console.WriteLine("No shipments available.");
            return;
        }

        for (int i = 0; i < shipmentCount; i++)
        {
            Console.WriteLine("\n----------------------------");

            shipments[i]!.DisplayShipmentDetails();
        }
    }

    // ==========================================
    // 6. FIND SHIPMENT
    // ==========================================

    public Shipment FindShipment(string shipmentId)
    {
        for (int i = 0; i < shipmentCount; i++)
        {
            if (shipments[i]!.ShipmentId.Equals(
                shipmentId,
                StringComparison.OrdinalIgnoreCase))
            {
                return shipments[i]!;
            }
        }

        throw new ShipmentNotFoundException(
            "Shipment not found. Please enter a valid shipment ID."
        );
    }

    // ==========================================
    // 7. METHOD OVERLOADING - EARLY BINDING
    // ==========================================

    public decimal CalculateCharge(double weight)
    {
        return (decimal)weight * 50;
    }

    public decimal CalculateCharge(double weight, double distance)
    {
        return (decimal)weight * 50 +
               (decimal)distance * 0.5m;
    }

    public decimal CalculateCharge(
        double weight,
        double distance,
        decimal insuranceCharge)
    {
        return (decimal)weight * 50 +
               (decimal)distance * 0.5m +
               insuranceCharge;
    }

    // ==========================================
    // 8. UPDATE SHIPMENT STATUS
    // ==========================================

    public void UpdateShipmentStatus(
        string shipmentId,
        string status)
    {
        string[] validStatuses =
        {
            "Booked",
            "In Transit",
            "Out for Delivery",
            "Delivered",
            "Cancelled"
        };

        bool valid = false;

        foreach (string item in validStatuses)
        {
            if (item.Equals(
                status,
                StringComparison.OrdinalIgnoreCase))
            {
                status = item;
                valid = true;
                break;
            }
        }

        if (!valid)
        {
            throw new ArgumentException(
                "Invalid delivery status."
            );
        }

        Shipment shipment = FindShipment(shipmentId);

        shipment.UpdateDeliveryStatus(status);

        Console.WriteLine("Shipment status updated successfully!");
    }

    // ==========================================
    // 9. CANCEL SHIPMENT
    // ==========================================

    public void CancelShipment(string shipmentId)
    {
        Shipment shipment = FindShipment(shipmentId);

        if (shipment.DeliveryStatus == "Delivered")
        {
            throw new InvalidOperationException(
                "Delivered shipment cannot be cancelled."
            );
        }

        shipment.UpdateDeliveryStatus("Cancelled");

        Console.WriteLine("Shipment cancelled successfully!");
    }

    // ==========================================
    // 10. SHIPMENT STATISTICS
    // ==========================================

    public (
        int TotalShipments,
        int DeliveredShipments,
        int PendingShipments,
        int CancelledShipments
    ) GetShipmentStatistics()
    {
        int delivered = 0;

        int pending = 0;

        int cancelled = 0;

        for (int i = 0; i < shipmentCount; i++)
        {
            string status = shipments[i]!.DeliveryStatus;

            if (status == "Delivered")
            {
                delivered++;
            }
            else if (status == "Cancelled")
            {
                cancelled++;
            }
            else
            {
                pending++;
            }
        }

        return (
            shipmentCount,
            delivered,
            pending,
            cancelled
        );
    }
}