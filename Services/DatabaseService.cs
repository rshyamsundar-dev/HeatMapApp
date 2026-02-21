using SQLite;
using HeatMapApp.Models;

namespace HeatMapApp.Services;

/// <summary>
/// Handles all SQLite database operations.
/// </summary>
public class DatabaseService
{
    private SQLiteAsyncConnection? _database;

    /// <summary>
    /// Initializes database and creates table if not exists.
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_database != null)
            return;

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "locations.db");
        _database = new SQLiteAsyncConnection(dbPath);

        await _database.CreateTableAsync<LocationEntity>();
    }

    /// <summary>
    /// Inserts a new location record.
    /// </summary>
    public Task InsertAsync(LocationEntity entity)
    {
        return _database!.InsertAsync(entity);
    }

    /// <summary>
    /// Returns ALL saved locations (use carefully).
    /// </summary>
    public Task<List<LocationEntity>> GetAllAsync()
    {
        return _database!.Table<LocationEntity>().ToListAsync();
    }

    /// <summary>
    /// Returns only the most recent N locations.
    /// Prevents map overload and crashes.
    /// </summary>
    public Task<List<LocationEntity>> GetRecentAsync(int count)
    {
        return _database!
            .Table<LocationEntity>()
            .OrderByDescending(x => x.Id)
            .Take(count)
            .ToListAsync();
    }
}