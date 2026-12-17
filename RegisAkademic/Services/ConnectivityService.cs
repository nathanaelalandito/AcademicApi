namespace RegisAkademic.Services;

public class ConnectivityService
{
    public bool IsConnected => Connectivity.Current.NetworkAccess == NetworkAccess.Internet;
    public event Action<bool>? ConnectivityChanged;

    public ConnectivityService()
    {
        Connectivity.Current.ConnectivityChanged += (_, e) =>
            ConnectivityChanged?.Invoke(e.NetworkAccess == NetworkAccess.Internet);
    }
}