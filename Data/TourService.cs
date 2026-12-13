using Microsoft.EntityFrameworkCore;
using VirtualTour.Models;

namespace VirtualTour.Data;

public class TourService : ITourService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public TourService(IDbContextFactory<AppDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<List<Tour>> GetToursAsync()
    {
        using var db = await _factory.CreateDbContextAsync();
        return await db.Tours
            .Include(t => t.Guide)
            .Include(t => t.Stops).ThenInclude(s => s.Place)
            .Include(t => t.Reviews)
            .ToListAsync();
    }

    public async Task<Tour?> GetTourAsync(int id)
    {
        using var db = await _factory.CreateDbContextAsync();
        var tour = await db.Tours
            .Include(t => t.Guide)
            .Include(t => t.Stops).ThenInclude(s => s.Place)
            .Include(t => t.Reviews)
            .FirstOrDefaultAsync(t => t.Id == id);

        tour?.Stops.Sort((a, b) => a.Order.CompareTo(b.Order));
        return tour;
    }

    public async Task<List<Place>> GetPlacesAsync()
    {
        using var db = await _factory.CreateDbContextAsync();
        return await db.Places.OrderBy(p => p.Name).ToListAsync();
    }

    public async Task<List<Guide>> GetGuidesAsync()
    {
        using var db = await _factory.CreateDbContextAsync();
        return await db.Guides.OrderBy(g => g.FullName).ToListAsync();
    }

    public async Task<int> CreateTourAsync(
        TourKind kind, string title, string description, int guideId, string? extra,
        List<(int PlaceId, int Minutes)> stops)
    {
        using var db = await _factory.CreateDbContextAsync();

        var tour = TourFactory.Create(kind, extra);
        tour.Title = title;
        tour.Description = description;
        tour.GuideId = guideId;

        foreach (var s in stops)
        {
            tour.AddStop(s.PlaceId, s.Minutes);
        }

        db.Tours.Add(tour);
        await db.SaveChangesAsync();
        return tour.Id;
    }
    public async Task UpdateTourAsync(
        int id, string title, string description, int guideId, string? extra,
        List<(int PlaceId, int Minutes)> stops)
    {
        using var db = await _factory.CreateDbContextAsync();
    
        var tour = await db.Tours
            .Include(t => t.Stops)
            .FirstOrDefaultAsync(t => t.Id == id)
            ?? throw new ArgumentException("Тур не найден.");
    
        tour.Title = title;
        tour.Description = description;
        tour.GuideId = guideId;
        tour.SetExtra(extra);

        // Остановки заменяются целиком
        db.TourStops.RemoveRange(tour.Stops);
        tour.Stops.Clear();
        foreach (var s in stops)
        {
            tour.AddStop(s.PlaceId, s.Minutes);
        }

        await db.SaveChangesAsync();
    }

    public async Task DeleteTourAsync(int id)
    {
        using var db = await _factory.CreateDbContextAsync();
    
        var tour = await db.Tours
            .Include(t => t.Stops)
            .Include(t => t.Reviews)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tour is null) return;

        db.Tours.Remove(tour);
        await db.SaveChangesAsync();
    }
}