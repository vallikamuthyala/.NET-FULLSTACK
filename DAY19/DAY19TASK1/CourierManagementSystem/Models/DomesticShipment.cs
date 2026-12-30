namespace CourierManagement.Models;

public class DomesticShipment : Shipment
{
    public double Distance { get; set; }
    public string State { get; set; }

    public DomesticShipment(
        string shipmentId,
        string senderName,
        string receiverName,
        string source,
        string destination,
        double weight,
        DateTime bookingDate,
        string deliveryStatus,
        double distance,
        string state)
        : base(shipmentId, senderName, receiverName,
              source, destination, weight, bookingDate, deliveryStatus)
    {
        Distance = distance;
        State = state;
    }

    public override decimal CalculateDeliveryCharge()
    {
        return (decimal)Weight * 50;
    }

    public override void DisplayShipmentDetails()
    {
        base.DisplayShipmentDetails();

        Console.WriteLine("Shipment Type: Domestic");
        Console.WriteLine("Distance: " + Distance);
        Console.WriteLine("State: " + State);
    }
}