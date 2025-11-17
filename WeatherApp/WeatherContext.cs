using Microsoft.EntityFrameworkCore;

public class WeatherContext : DbContext
{
    public DbSet<WeatherRecord> WeatherRecords { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=weather.db");
    }
}