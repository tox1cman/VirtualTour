namespace VirtualTour.Models;

public record TourLink(int Id, string Title);

public record PlaceMarker(
    string Name,
    string Description,
    string Category,
    string Icon,
    double Lat,
    double Lng,
    string? ImageUrl,
    List<TourLink> Tours);