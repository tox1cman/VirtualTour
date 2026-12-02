namespace VirtualTour.Models;

public class ThemedTour : Tour
{
    public string Theme { get; set; } = "";

    public override string TypeName => "Тематический тур";

    // Наценка 20% за тематическое сопровождение
    public override decimal CalculatePrice() => Math.Round(base.CalculatePrice() * 1.2m, 0);

    public override string ExtraInfo => $"Тема: {Theme}";
}