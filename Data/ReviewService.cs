using Microsoft.EntityFrameworkCore;
using VirtualTour.Models;

namespace VirtualTour.Data;

public class ReviewService : IReviewService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public ReviewService(IDbContextFactory<AppDbContext> factory)
    {
        _factory = factory;
    }

    public async Task AddReviewAsync(int tourId, string authorName, int rating, string text)
    {
        using var db = await _factory.CreateDbContextAsync();

        var tour = await db.Tours.FindAsync(tourId)
            ?? throw new ArgumentException("Тур не найден.");

        tour.AddReview(authorName, rating, text);   // проверка внутри Review

        await db.SaveChangesAsync();
    }
}