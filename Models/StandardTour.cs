namespace VirtualTour.Models;

public class StandardTour : Tour
{
    public override string TypeName => "Обычный тур";
    public override TourKind Variant => TourKind.Standard;
}