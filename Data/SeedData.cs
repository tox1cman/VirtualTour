using VirtualTour.Models;

namespace VirtualTour.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext db)
    {
        if (db.Tours.Any()) return;

        var redSquare = new Place { Name = "Красная площадь", Description = "Главная площадь Москвы.", Latitude = 55.7539, Longitude = 37.6208, Category = PlaceCategory.Architecture, ImageUrl = "images/places/red-square.jpg" };
        var tretyakov = new Place { Name = "Третьяковская галерея", Description = "Крупнейший музей русского искусства.", Latitude = 55.7415, Longitude = 37.6208, Category = PlaceCategory.Museum, ImageUrl = "images/places/tretyakov.jpg" };
        var gorky = new Place { Name = "Парк Горького", Description = "Центральный парк культуры и отдыха.", Latitude = 55.7312, Longitude = 37.6014, Category = PlaceCategory.Park, ImageUrl = "images/places/gorky-park.jpg" };
        var vorobyovy = new Place { Name = "Воробьёвы горы", Description = "Смотровая площадка с видом на город.", Latitude = 55.7099, Longitude = 37.5426, Category = PlaceCategory.Nature, ImageUrl = "images/places/vorobyovy-gory.jpg" };

        var anna = new Guide { FullName = "Анна Смирнова", Bio = "Историк, 8 лет проводит экскурсии.", Languages = "Русский, English" };
        var ivan = new Guide { FullName = "Иван Петров", Bio = "Краевед и фотограф.", Languages = "Русский" };

        var classic = new StandardTour
        {
            Title = "Классическая Москва",
            Description = "Знакомство с главными достопримечательностями центра.",
            Guide = anna,
            Stops =
            {
                new TourStop { Place = redSquare, Order = 1, DurationMinutes = 60 },
                new TourStop { Place = tretyakov, Order = 2, DurationMinutes = 90 },
                new TourStop { Place = gorky, Order = 3, DurationMinutes = 45 }
            },
            Reviews =
            {
                new Review("Мария", 5, "Отличный маршрут!")
            }
        };

        var green = new ThemedTour
        {
            Title = "Зелёная Москва",
            Description = "Парки и виды на город.",
            Theme = "Природа и виды",
            Guide = ivan,
            Stops =
            {
                new TourStop { Place = gorky, Order = 1, DurationMinutes = 60 },
                new TourStop { Place = vorobyovy, Order = 2, DurationMinutes = 60 }
            }
        };

        var audio = new AudioTour
        {
            Title = "Аудиопрогулка по центру",
            Description = "Прогулка по центру с аудиогидом в наушниках.",
            AudioLanguage = "Русский",
            Guide = anna,
            Stops =
            {
                new TourStop { Place = redSquare, Order = 1, DurationMinutes = 40 },
                new TourStop { Place = tretyakov, Order = 2, DurationMinutes = 60 }
            }
        };

        db.Tours.AddRange(classic, green, audio);
        db.SaveChanges();
    }
}