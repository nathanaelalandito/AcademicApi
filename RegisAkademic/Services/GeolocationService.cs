using NamaProjectFrontend.DTO;

namespace RegisAkademic.Services;

public class GeolocationService
{
    public async Task<LocationResult> GetCurrentLocationAsync()
    {
        try
        {
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
            {
                return new LocationResult
                {
                    Success = false,
                    ErrorMessage = "Izin lokasi ditolak. Aktifkan izin lokasi di pengaturan perangkat untuk melakukan check-in."
                };
            }

            var req = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var loc = await Geolocation.Default.GetLocationAsync(req);
            if (loc == null)
                return new LocationResult { Success = false, ErrorMessage = "Lokasi gagal diperoleh. Pastikan GPS aktif." };

            return new LocationResult
            {
                Success = true,
                Latitude = loc.Latitude,
                Longitude = loc.Longitude,
                Accuracy = loc.Accuracy
            };
        }
        catch (FeatureNotSupportedException)
        {
            return new LocationResult { Success = false, ErrorMessage = "Fitur lokasi tidak didukung pada perangkat ini." };
        }
        catch (FeatureNotEnabledException)
        {
            return new LocationResult { Success = false, ErrorMessage = "Layanan lokasi (GPS) sedang nonaktif." };
        }
        catch (PermissionException)
        {
            return new LocationResult { Success = false, ErrorMessage = "Izin lokasi belum diberikan." };
        }
        catch (Exception ex)
        {
            return new LocationResult { Success = false, ErrorMessage = $"Gagal mengambil lokasi: {ex.Message}" };
        }
    }
}