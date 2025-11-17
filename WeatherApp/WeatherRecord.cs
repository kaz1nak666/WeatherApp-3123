using System;

public class WeatherRecord
{
    public int Id { get; set; }
    public required string City { get; set; }
    public double Temperature { get; set; }
    public DateTime RecordedAt { get; set; }
}