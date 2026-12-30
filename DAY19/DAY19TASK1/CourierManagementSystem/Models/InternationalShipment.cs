using CourierManagement.Interfaces;

namespace CourierManagement.Models;

public class InternationalShipment : Shipment,
    ITrackable, IInsurable, IDeliverable
{
    public string DestinationCountry { get; set; }
    public decimal CustomsCharge { get; set; }
    public decimal InternationalShippingCharge { get; set; }

    private string currentLocation = "Origin Facility";

    public InternationalShipment(
        string shipmentId,
        string senderName,
        string receiverName,
        string source,
        string destination,
        double weight,
        DateTime bookingDate,
        string deliveryStatus,
        string destinationCountry,
        decimal customsCharge,
        decimal internationalShippingCharge)
        : base(shipmentId, senderName, receiverName,
              source, destination, weight, bookingDate, deliveryStatus)
    {
        DestinationCountry = destinationCountry;
        CustomsCharge = customsCharge;
        InternationalShippingCharge = internationalShippingCharge;
    }

    public override decimal CalculateDeliveryCharge()
    {
        return ((decimal)Weight * InternationalShippingCharge)
                + CustomsCharge;
    }

    public override void DisplayShipmentDetails()
    {
        base.DisplayShipmentDetails();

        Console.WriteLine("Shipment Type: International");
        Console.WriteLine("Destination Country: " + DestinationCountry);
        Console.WriteLine("Customs Charge: " + CustomsCharge);
    }

    // ITrackable Implementation

    public void TrackShipment()
    {
        Console.WriteLine("Tracking Shipment: " + ShipmentId);
        Console.WriteLine("Current Location: " + currentLocation);
    }

    public string GetCurrentLocation()
    {
        return currentLocation;
    }

    // IInsurable Implementation

    public decimal CalculateInsurance()
    {
        return (decimal)Weight * 20;
    }

    public void DisplayInsuranceDetails()
    {
        Console.WriteLine("Insurance Charge: Rs. " + CalculateInsurance());
    }

    // IDeliverable Implementation

    public void DeliverShipment()
    {
        currentLocation = Destination;
        UpdateDeliveryStatus("Delivered");

        Console.WriteLine("Shipment Delivered Successfully!");
    }
}