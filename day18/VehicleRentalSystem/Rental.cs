namespace VehicleRentalSystem;

public class Rental
{
    public int BookingId { get; }
    public Vehicle Vehicle { get; }
    public Customer Customer { get; }
    public int RentalDays { get; }
    public decimal DiscountPercentage { get; }
    public decimal AdditionalCharges { get; }
    public decimal BaseAmount { get; }
    public decimal FixedVehicleCharge { get; }
    public decimal DiscountAmount { get; }
    public decimal GSTAmount { get; }
    public decimal FinalAmount { get; }

    public Rental(int bookingId, Vehicle vehicle, Customer customer, int days,
        decimal discountPercentage, decimal additionalCharges)
    {
        BookingId = bookingId;
        Vehicle = vehicle;
        Customer = customer;
        RentalDays = days;
        DiscountPercentage = discountPercentage;
        AdditionalCharges = additionalCharges;

        BaseAmount = vehicle.RentalPricePerDay * days;
        FixedVehicleCharge = vehicle.CalculateRental(days) - BaseAmount;
        decimal subtotal = BaseAmount + FixedVehicleCharge + additionalCharges;
        DiscountAmount = subtotal * discountPercentage / 100m;
        decimal taxable = subtotal - DiscountAmount;
        GSTAmount = Vehicle.CalculateGST(taxable);
        FinalAmount = taxable + GSTAmount;
    }

    public void DisplayInvoice()
    {
        Console.WriteLine("\n============== RENTAL INVOICE ==============");
        Console.WriteLine($"Booking ID: {BookingId}");
        Console.WriteLine($"Customer: {Customer.CustomerName}");
        Console.WriteLine($"Vehicle: {Vehicle.VehicleName}");
        Console.WriteLine($"Days: {RentalDays}");
        Console.WriteLine($"Base rental: Rs. {BaseAmount:N2}");
        Console.WriteLine($"Vehicle fixed charge: Rs. {FixedVehicleCharge:N2}");
        Console.WriteLine($"Additional charges: Rs. {AdditionalCharges:N2}");
        Console.WriteLine($"Subtotal: Rs. {(BaseAmount + FixedVehicleCharge + AdditionalCharges):N2}");
        Console.WriteLine($"Discount ({DiscountPercentage}%): Rs. {DiscountAmount:N2}");
        Console.WriteLine($"GST ({Vehicle.GST_RATE}%): Rs. {GSTAmount:N2}");
        Console.WriteLine($"FINAL AMOUNT: Rs. {FinalAmount:N2}");
        Console.WriteLine("Vehicle booked successfully!");
    }
}
