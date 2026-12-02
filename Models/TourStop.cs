namespace VirtualTour.Models;

public class TourStop
{
    public int Id { get; set; }

    public int TourId { get; set; }
    public Tour? Tour { get; set; }

    public int PlaceId { get; set; }
    public Place? Place { get; set; }

    public int Order { get; set; }
    public int DurationMinutes { get; set; }
}