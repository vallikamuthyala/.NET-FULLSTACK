namespace CourierManagement.Utilities;

public static class InputHelper
{
    public static double ReadWeight()
    {
        while (true)
        {
            try
            {
                Console.Write("Enter Package Weight: ");

                double weight = double.Parse(Console.ReadLine()!);

                if (weight <= 0 || weight > 50)
                {
                    throw new ArgumentException(
                        "Weight must be greater than 0 and not exceed 50 kg.");
                }

                return weight;
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter numbers only.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: Number is too large.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}