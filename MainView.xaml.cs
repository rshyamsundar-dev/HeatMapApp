using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using HeatMapApp.Models;
using HeatMapApp.Services;

namespace HeatMapApp;

public partial class MainView : ContentPage
{
    private readonly LocationService _locationService = new();
    private readonly DatabaseService _databaseService = new();

    private const int MaxVisiblePoints = 60;
    private readonly Queue<Circle> _visibleCircles = new();

    private Pin? _currentLocationPin;
    private bool _mapCentered = false;

    public MainView()
    {
        InitializeComponent();
        InitializeAsync();
    }

    /// <summary>
    /// Initialize database, reload saved heat points, then start tracking.
    /// </summary>
    private async void InitializeAsync()
    {
        await _databaseService.InitializeAsync();

        // 🔹 Reload previously saved locations from SQLite
        var savedLocations = await _databaseService.GetRecentAsync(100);

        foreach (var loc in savedLocations)
        {
            AddHeatAndMarker(loc.Latitude, loc.Longitude);
        }

        await StartTrackingAsync();
    }

    /// <summary>
    /// Start continuous location tracking.
    /// </summary>
    private async Task StartTrackingAsync()
    {
        await _locationService.StartTrackingAsync(async (location) =>
        {
            // Save to SQLite
            await _databaseService.InsertAsync(new LocationEntity
            {
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                Timestamp = DateTime.UtcNow
            });

            MainThread.BeginInvokeOnMainThread(() =>
            {
                AddHeatAndMarker(location.Latitude, location.Longitude);

                // Center map only once
                if (!_mapCentered)
                {
                    HeatMap.MoveToRegion(
                        MapSpan.FromCenterAndRadius(
                            new Location(location.Latitude, location.Longitude),
                            Distance.FromKilometers(0.5)));

                    _mapCentered = true;
                }
            });
        });
    }

    /// <summary>
    /// Adds heat circle and moving marker to map.
    /// </summary>
    private void AddHeatAndMarker(double lat, double lon)
    {
        var location = new Location(lat, lon);

        // 🔵 Heat Circle (visible when zoomed out)
        var circle = new Circle
        {
            Center = location,
            Radius = Distance.FromMeters(70),
            StrokeColor = Colors.Transparent,
            FillColor = Colors.Blue.WithAlpha(0.45f)
        };

        HeatMap.MapElements.Add(circle);
        _visibleCircles.Enqueue(circle);

        // Memory protection
        if (_visibleCircles.Count > MaxVisiblePoints)
        {
            var oldCircle = _visibleCircles.Dequeue();
            HeatMap.MapElements.Remove(oldCircle);
        }

        // 🔵 Moving location marker
        if (_currentLocationPin == null)
        {
            _currentLocationPin = new Pin
            {
                Label = "Current Location",
                Location = location,
                Type = PinType.Place
            };

            HeatMap.Pins.Add(_currentLocationPin);
        }
        else
        {
            _currentLocationPin.Location = location;
        }
    }
}