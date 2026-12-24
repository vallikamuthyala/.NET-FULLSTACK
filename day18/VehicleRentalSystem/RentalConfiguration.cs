namespace VehicleRentalSystem;

public class RentalConfiguration
{
    public decimal DefaultHelmetCharge { get; private set; }
    public decimal DefaultInsuranceCharge { get; private set; }
    public decimal DefaultGpsCharge { get; private set; }

    private RentalConfiguration()
    {
        DefaultHelmetCharge = 100m;
        DefaultInsuranceCharge = 500m;
        DefaultGpsCharge = 200m;
    }

    public static RentalConfiguration Create() => new RentalConfiguration();
}
