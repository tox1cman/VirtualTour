namespace VirtualTour.Models;

public class Review
{
    public int Id { get; private set; }

    public int TourId { get; private set; }
    public Tour? Tour { get; private set; }

    public string AuthorName { get; private set; } = "";
    public int Rating { get; private set; }
    public string Text { get; private set; } = "";
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    // Нужен только для Entity Framework, из кода его вызвать нельзя
    private Review() { }

    public Review(string authorName, int rating, string text)
    {
        if (string.IsNullOrWhiteSpace(authorName))
            throw new ArgumentException("Введите ваше имя.");
        if (authorName.Trim().Length > 50)
            throw new ArgumentException("Имя не должно быть длиннее 50 символов.");
        if (rating < 1 || rating > 5)
            throw new ArgumentException("Оценка должна быть от 1 до 5.");
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Напишите текст отзыва.");
        if (text.Trim().Length > 1000)
            throw new ArgumentException("Отзыв не должен быть длиннее 1000 символов.");

        AuthorName = authorName.Trim();
        Rating = rating;
        Text = text.Trim();
    }
}