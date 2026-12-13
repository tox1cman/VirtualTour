namespace VirtualTour.Models;

public class AudioTour : Tour
{
    public string AudioLanguage { get; set; } = "Русский";

    public override string TypeName => "Аудиотур";

    // К базовой цене добавляется аренда аудиогида
    public override decimal CalculatePrice() => base.CalculatePrice() + 300m;

    public override string ExtraInfo => $"Язык аудиогида: {AudioLanguage}";
    public override TourKind Variant => TourKind.Audio;

    public override string ExtraValue => AudioLanguage;

    public override void SetExtra(string? extra) =>
        AudioLanguage = string.IsNullOrWhiteSpace(extra) ? "Русский" : extra.Trim();
}