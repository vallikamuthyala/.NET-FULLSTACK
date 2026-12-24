namespace VehicleRentalSystem;

public class Customer
{
    public string CustomerName { get; set; }
    public string CustomerEmail { get; set; }
    public string PhoneNumber { get; set; }
    public int Age { get; set; }
    public string City { get; set; }

    public Customer(string customerName, string email, string phoneNumber, int age, string city)
    {
        CustomerName = customerName;
        CustomerEmail = email;
        PhoneNumber = phoneNumber;
        Age = age;
        City = city;
    }

    public static Customer RegisterCustomer(string customerName, string email, string phoneNumber, int age, string city)
    {
        return new Customer(customerName, email, phoneNumber, age, city);
    }

    public void Display() =>
        Console.WriteLine($"{CustomerName} | {CustomerEmail} | {PhoneNumber} | Age {Age} | {City}");
}
