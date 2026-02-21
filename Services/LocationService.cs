using Microsoft.Maui.Devices.Sensors;

namespace HeatMapApp.Services;

public class LocationService
{
    private CancellationTokenSource? _cts;
    private Location? _lastLocation;

    public async Task StartTrackingAsync(Func<Location, Task> onLocationUpdated)
    {
        _cts = new CancellationTokenSource();

        while (!_cts.IsCancellationRequested)
        {
            try
            {
                var request = new GeolocationRequest(
                    GeolocationAccuracy.High,
                    TimeSpan.FromSeconds(10));

                var location = await Geolocation.Default
                    .GetLocationAsync(request, _cts.Token);

                if (location != null)
                {
                    if (_lastLocation == null ||
                        Location.CalculateDistance(
                            _lastLocation,
                            location,
                            DistanceUnits.Kilometers) > 0.01) // 10 meters
                    {
                        _lastLocation = location;
                        await onLocationUpdated(location);
                    }
                }
            }
            catch
            {
            }

            await Task.Delay(3000, _cts.Token);
        }
    }

    public void StopTracking()
    {
        _cts?.Cancel();
    }
}