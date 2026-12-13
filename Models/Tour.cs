namespace VirtualTour.Models;

public abstract class Tour
{
    public int Id { get; set; }
    private string _title = "";
    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название тура не может быть пустым.");
            _title = value.Trim();
        }
    }
    public string Description { get; set; } = "";

    public int GuideId { get; set; }
    public Guide? Guide { get; set; }

    public List<TourStop> Stops { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();

    public double AverageRating =>
        Reviews.Count == 0 ? 0 : Reviews.Average(r => r.Rating);

    public int TotalDurationMinutes => Stops.Sum(s => s.DurationMinutes);
    public string? CoverImageUrl => Stops
    .OrderBy(s => s.Order)
    .Select(s => s.Place?.ImageUrl)
    .FirstOrDefault(url => !string.IsNullOrWhiteSpace(url));
    public double TotalDistanceKm
    {
        get
        {
            var places = Stops
                .OrderBy(s => s.Order)
                .Select(s => s.Place)
                .OfType<Place>()
                .ToList();

            double total = 0;
            for (int i = 1; i < places.Count; i++)
            {
                total += places[i - 1].DistanceTo(places[i]);
            }
            return total;
        }
    }

    // Название вида тура: у каждого наследника своё
    public abstract string TypeName { get; }

    // Базовая цена: 500 ₽ за час. Наследники могут её менять.
    public virtual decimal CalculatePrice() =>
        Math.Round(TotalDurationMinutes / 60m * 500m, 0);

    // Дополнительная информация о туре (по умолчанию её нет)
    public virtual string ExtraInfo => "";
    // Вид тура (нужен, например, чтобы страница редактирования знала тип)
    public abstract TourKind Variant { get; }

    // Значение дополнительного поля: язык аудиогида или тема
    public virtual string ExtraValue => "";

    // Изменение дополнительного поля у конкретного вида тура
    public virtual void SetExtra(string? extra) { }
    
    public void AddStop(int placeId, int minutes)
    {
        if (minutes <= 0)
            throw new ArgumentException("Время остановки должно быть больше нуля.");

        Stops.Add(new TourStop
        {
            PlaceId = placeId,
            Order = Stops.Count + 1,
            DurationMinutes = minutes
        });
    }

    public void AddReview(string authorName, int rating, string text)
    {
        Reviews.Add(new Review(authorName, rating, text));
    }
}