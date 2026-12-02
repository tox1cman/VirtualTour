namespace VirtualTour.Data;

public interface IReviewService
{
    Task AddReviewAsync(int tourId, string authorName, int rating, string text);
}