using VirtualTour.Models;

namespace VirtualTour.Data;

public interface ITourService
{
    Task<List<Tour>> GetToursAsync();
    Task<Tour?> GetTourAsync(int id);
    Task<List<Place>> GetPlacesAsync();
    Task<List<Guide>> GetGuidesAsync();
    Task<int> CreateTourAsync(
        TourKind kind, string title, string description, int guideId, string? extra,
        List<(int PlaceId, int Minutes)> stops);
    Task UpdateTourAsync(
        int id, string title, string description, int guideId, string? extra,
        List<(int PlaceId, int Minutes)> stops);

    Task DeleteTourAsync(int id);
}