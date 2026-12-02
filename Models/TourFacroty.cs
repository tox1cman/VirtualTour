namespace VirtualTour.Models;

public static class TourFactory
{
    public static Tour Create(TourKind kind, string? extra) => kind switch
    {
        TourKind.Audio => new AudioTour
        {
            AudioLanguage = string.IsNullOrWhiteSpace(extra) ? "Русский" : extra.Trim()
        },
        TourKind.Themed => new ThemedTour
        {
            Theme = string.IsNullOrWhiteSpace(extra) ? "Без темы" : extra.Trim()
        },
        _ => new StandardTour()
    };
}