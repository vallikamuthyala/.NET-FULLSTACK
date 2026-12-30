using CourierManagement.Interfaces;

namespace CourierManagement.Models;

public struct PackageDimensions : IMeasurable
{
    public double Length { get; set; }

    public double Width { get; set; }

    public double Height { get; set; }

    public PackageDimensions(double length, double width, double height)
    {
        Length = length;
        Width = width;
        Height = height;
    }

    // Calculate package volume
    public double CalculateVolume()
    {
        return Length * Width * Height;
    }

    // Calculate volumetric weight
    public double CalculateVolumetricWeight()
    {
        return CalculateVolume() / 5000;
    }

    // Display package dimensions
    public void DisplayDimensions()
    {
        Console.WriteLine($"Length: {Length} cm");
        Console.WriteLine($"Width: {Width} cm");
        Console.WriteLine($"Height: {Height} cm");

        Console.WriteLine($"Volume: {CalculateVolume()} cm³");

        Console.WriteLine(
            $"Volumetric Weight: {CalculateVolumetricWeight()} kg"
        );
    }
}