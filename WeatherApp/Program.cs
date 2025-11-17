using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main(string[] args)
    {
        using var context = new WeatherContext();

        var random = new Random();

        // Добавляем 5 записей для Казани
        for (int i = 0; i < 5; i++)
        {
            var kazanTemp = random.Next(-10, 30);
            var kazanRecord = new WeatherRecord
            {
                City = "Казань",
                Temperature = kazanTemp,
                RecordedAt = DateTime.UtcNow
            };
            context.WeatherRecords.Add(kazanRecord);
        }

        // Добавляем 5 записей для Набережных Челнов
        for (int i = 0; i < 5; i++)
        {
            var nchelnyTemp = random.Next(-10, 30);
            var nchelnyRecord = new WeatherRecord
            {
                City = "Набережные Челны",
                Temperature = nchelnyTemp,
                RecordedAt = DateTime.UtcNow
            };
            context.WeatherRecords.Add(nchelnyRecord);
        }

        context.SaveChanges();

        // Выводим статистику по каждому городу
        var cities = new[] { "Казань", "Набережные Челны" };

        foreach (var city in cities)
        {
            var records = context.WeatherRecords.Where(w => w.City == city).ToList();

            if (records.Any())
            {
                var avgTemp = records.Average(w => w.Temperature);
                Console.WriteLine($"Город: {city}: {avgTemp:F1}°C ({records.Count} записей)");
            }
            else
            {
                Console.WriteLine($"Нет данных для {city}.");
            }
        }
    }
}