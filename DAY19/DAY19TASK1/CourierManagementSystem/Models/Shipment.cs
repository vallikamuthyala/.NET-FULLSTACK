namespace CourierManagement.Models;

public class Shipment
{
    public string ShipmentId { get; set; }
    public string SenderName { get; set; }
    public string ReceiverName { get; set; }
    public string Source { get; set; }
    public string Destination { get; set; }
    public double Weight { get; set; }
    public DateTime BookingDate { get; set; }
    public string DeliveryStatus { get; set; }

    public Shipment(
        string shipmentId,
        string senderName,
        string receiverName,
        string source,
        string destination,
        double weight,
        DateTime bookingDate,
        string deliveryStatus)
    {
        ShipmentId = shipmentId;
        SenderName = senderName;
        ReceiverName = receiverName;
        Source = source;
        Destination = destination;
        Weight = weight;
        BookingDate = bookingDate;
        DeliveryStatus = deliveryStatus;
    }

    public virtual decimal CalculateDeliveryCharge()
    {
        return (decimal)Weight * 50;
    }

    public virtual void DisplayShipmentDetails()
    {
        Console.WriteLine("Shipment ID: " + ShipmentId);
        Console.WriteLine("Sender: " + SenderName);
        Console.WriteLine("Receiver: " + ReceiverName);
        Console.WriteLine("Source: " + Source);
        Console.WriteLine("Destination: " + Destination);
        Console.WriteLine("Weight: " + Weight + " kg");
        Console.WriteLine("Booking Date: " + BookingDate);
        Console.WriteLine("Status: " + DeliveryStatus);
    }

    public virtual void UpdateDeliveryStatus(string status)
    {
        DeliveryStatus = status;
    }
}