using Microsoft.Maui.Storage;

namespace RegisAkademic.Services
{
    public class UserSessionService
    {
        private const string KeyRole = "auth_role";
        private const string KeyUsername = "auth_username";
        private const string KeyNama = "auth_nama";
        private const string KeyMahasiswaId = "auth_mhs_id";
        private const string KeyDosenId = "auth_dosen_id";
        private const string KeyLastSync = "last_sync_time";

        public event Action? OnSessionChanged;

        public string ActiveUserType => Preferences.Default.Get(KeyRole, string.Empty);
        public string Username => Preferences.Default.Get(KeyUsername, string.Empty);
        public string ActiveUserName => Preferences.Default.Get(KeyNama, string.Empty);

        public int ActiveMahasiswaId => Preferences.Default.Get(KeyMahasiswaId, 0);
        public int ActiveDosenId => Preferences.Default.Get(KeyDosenId, 0);

        public DateTime? LastSyncTime
        {
            get
            {
                var raw = Preferences.Default.Get(KeyLastSync, string.Empty);
                return DateTime.TryParse(raw, out var dt) ? dt : null;
            }
        }

        public bool IsLoggedIn => !string.IsNullOrEmpty(ActiveUserType);

        public void SetLoginSession(string role, string username, string nama, int? mahasiswaId, int? dosenId)
        {
            Preferences.Default.Set(KeyRole, role);
            Preferences.Default.Set(KeyUsername, username);
            Preferences.Default.Set(KeyNama, nama);
            Preferences.Default.Set(KeyMahasiswaId, mahasiswaId ?? 0);
            Preferences.Default.Set(KeyDosenId, dosenId ?? 0);
            OnSessionChanged?.Invoke();
        }

        public void UpdateLastSync(DateTime? time = null)
        {
            Preferences.Default.Set(KeyLastSync, (time ?? DateTime.Now).ToString("O"));
            OnSessionChanged?.Invoke();
        }

        public void Logout()
        {
            Preferences.Default.Remove(KeyRole);
            Preferences.Default.Remove(KeyUsername);
            Preferences.Default.Remove(KeyNama);
            Preferences.Default.Remove(KeyMahasiswaId);
            Preferences.Default.Remove(KeyDosenId);
            OnSessionChanged?.Invoke();
        }
    }
}