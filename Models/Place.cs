namespace VirtualTour.Models;

public class Place
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    private double _latitude;
    public double Latitude
    {
        get => _latitude;
        set
        {
            if (value < -90 || value > 90)
                throw new ArgumentOutOfRangeException(nameof(value), "Широта должна быть от -90 до 90.");
            _latitude = value;
        }
    }

    private double _longitude;
    public double Longitude
    {
        get => _longitude;
        set
        {
            if (value < -180 || value > 180)
                throw new ArgumentOutOfRangeException(nameof(value), "Долгота должна быть от -180 до 180.");
            _longitude = value;
        }
    }
    public PlaceCategory Category { get; set; }
    public string? ImageUrl { get; set; }

    // Расстояние по прямой до другого места, км (формула гаверсинуса)
    public double DistanceTo(Place other)
    {
        const double earthRadiusKm = 6371.0;

        double dLat = ToRadians(other.Latitude - Latitude);
        double dLon = ToRadians(other.Longitude - Longitude);

        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(ToRadians(Latitude)) * Math.Cos(ToRadians(other.Latitude)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        return earthRadiusKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180;
}