namespace VirtualTour.Models;

public class Guide
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Bio { get; set; } = "";
    public string Languages { get; set; } = "";   // например: "Русский, English"

    public List<Tour> Tours { get; set; } = new();
}