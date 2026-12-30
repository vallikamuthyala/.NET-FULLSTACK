using CourierManagement.Interfaces;

namespace CourierManagement.Models;

public class ExpressShipment : DomesticShipment, ITrackable, IDeliverable
{
    public int PriorityLevel { get; set; }
    public int ExpectedDeliveryHours { get; set; }

    private string currentLocation = "Express Sorting Hub";

    public ExpressShipment(
        string shipmentId,
        string senderName,
        string receiverName,
        string source,
        string destination,
        double weight,
        DateTime bookingDate,
        string deliveryStatus,
        double distance,
        string state,
        int priorityLevel,
        int expectedDeliveryHours)
        : base(shipmentId, senderName, receiverName,
              source, destination, weight, bookingDate,
              deliveryStatus, distance, state)
    {
        PriorityLevel = priorityLevel;
        ExpectedDeliveryHours = expectedDeliveryHours;
    }

    public override decimal CalculateDeliveryCharge()
    {
        return base.CalculateDeliveryCharge() + 200;
    }

    public override void DisplayShipmentDetails()
    {
        base.DisplayShipmentDetails();

        Console.WriteLine("Shipment Type: Express");
        Console.WriteLine("Priority Level: " + PriorityLevel);
        Console.WriteLine("Expected Delivery Hours: " + ExpectedDeliveryHours);
    }

    // ITrackable Implementation

    public void TrackShipment()
    {
        Console.WriteLine("Tracking Express Shipment: " + ShipmentId);
        Console.WriteLine("Current Location: " + currentLocation);
    }

    public string GetCurrentLocation()
    {
        return currentLocation;
    }

    // IDeliverable Implementation

    public void DeliverShipment()
    {
        currentLocation = Destination;
        UpdateDeliveryStatus("Delivered");

        Console.WriteLine("Express Shipment Delivered!");
    }
}