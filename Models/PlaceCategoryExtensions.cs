namespace VirtualTour.Models;

public static class PlaceCategoryExtensions
{
    public static string ToDisplayName(this PlaceCategory c) => c switch
    {
        PlaceCategory.Museum => "Музей",
        PlaceCategory.Park => "Парк",
        PlaceCategory.Architecture => "Архитектура",
        PlaceCategory.Nature => "Природа",
        PlaceCategory.Restaurant => "Ресторан",
        _ => "Другое"
    };

    public static string ToEmoji(this PlaceCategory c) => c switch
    {
        PlaceCategory.Museum => "🏛️",
        PlaceCategory.Park => "🌳",
        PlaceCategory.Architecture => "🏰",
        PlaceCategory.Nature => "⛰️",
        PlaceCategory.Restaurant => "🍽️",
        _ => "📍"
    };
}