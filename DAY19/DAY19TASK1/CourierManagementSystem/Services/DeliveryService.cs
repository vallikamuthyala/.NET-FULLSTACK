namespace CourierManagement.Services;

public class DeliveryService
{
    public (decimal Subtotal, decimal GSTAmount, decimal FinalAmount)
        CalculateShipmentBill(
            decimal deliveryCharge,
            decimal insuranceCharge,
            decimal customsCharge)
    {
        decimal subtotal =
            deliveryCharge + insuranceCharge + customsCharge;

        decimal gstAmount = subtotal * 0.18m;

        decimal finalAmount = subtotal + gstAmount;

        return (subtotal, gstAmount, finalAmount);
    }

    public void DisplayInvoice(
        decimal deliveryCharge,
        decimal insuranceCharge,
        decimal customsCharge)
    {
        var bill = CalculateShipmentBill(
            deliveryCharge,
            insuranceCharge,
            customsCharge
        );

        Console.WriteLine("\n================================");
        Console.WriteLine("        SHIPMENT INVOICE");
        Console.WriteLine("================================");

        Console.WriteLine($"Delivery Charge : Rs. {deliveryCharge}");
        Console.WriteLine($"Insurance Charge: Rs. {insuranceCharge}");
        Console.WriteLine($"Customs Charge  : Rs. {customsCharge}");

        Console.WriteLine("--------------------------------");

        Console.WriteLine($"Subtotal        : Rs. {bill.Subtotal}");
        Console.WriteLine($"GST (18%)       : Rs. {bill.GSTAmount}");
        Console.WriteLine($"Final Amount    : Rs. {bill.FinalAmount}");

        Console.WriteLine("================================");
    }
}