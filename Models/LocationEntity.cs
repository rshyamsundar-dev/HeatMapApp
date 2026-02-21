using SQLite;

namespace HeatMapApp.Models;

/// <summary>
/// Represents a stored location record.
/// </summary>
public class LocationEntity
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// Latitude coordinate.
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// Longitude coordinate.
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// Timestamp when location was recorded (UTC).
    /// </summary>
    public DateTime Timestamp { get; set; }
}
