using Microsoft.EntityFrameworkCore;
using VirtualTour.Models;

namespace VirtualTour.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Place> Places => Set<Place>();
    public DbSet<Guide> Guides => Set<Guide>();
    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<TourStop> TourStops => Set<TourStop>();
    public DbSet<Review> Reviews => Set<Review>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Все виды туров хранятся в одной таблице, тип определяет колонка Kind
        modelBuilder.Entity<Tour>()
            .HasDiscriminator<string>("Kind")
            .HasValue<StandardTour>("Standard")
            .HasValue<AudioTour>("Audio")
            .HasValue<ThemedTour>("Themed");
    }
}