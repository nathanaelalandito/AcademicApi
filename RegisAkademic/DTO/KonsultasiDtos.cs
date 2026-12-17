using System.ComponentModel.DataAnnotations;

namespace NamaProjectFrontend.DTO;

public class JadwalKonsultasiDto
{
    public int JadwalKonsultasiId { get; set; }
    public int DosenId { get; set; }
    public string NamaDosen { get; set; } = string.Empty;
    public DateOnly Tanggal { get; set; }
    public TimeOnly JamMulai { get; set; }
    public TimeOnly JamSelesai { get; set; }
    public string Metode { get; set; } = "TatapMuka";
    public string Lokasi { get; set; } = string.Empty;
    public string? Keterangan { get; set; }
    public string StatusJadwal { get; set; } = "Tersedia";
}

public class CreateJadwalRequest
{
    public int DosenId { get; set; }
    [Required] public DateOnly Tanggal { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
    [Required] public TimeOnly JamMulai { get; set; } = new(9, 0);
    [Required] public TimeOnly JamSelesai { get; set; } = new(10, 0);
    [Required] public string Metode { get; set; } = "TatapMuka";
    [Required, StringLength(200)] public string Lokasi { get; set; } = string.Empty;
    [StringLength(300)] public string? Keterangan { get; set; }
}

public class KonsultasiDto
{
    public int KonsultasiId { get; set; }
    public int JadwalKonsultasiId { get; set; }
    public int MahasiswaId { get; set; }
    public string NamaMahasiswa { get; set; } = string.Empty;
    public string NimMahasiswa { get; set; } = string.Empty;
    public int DosenId { get; set; }
    public string NamaDosen { get; set; } = string.Empty;
    public DateOnly Tanggal { get; set; }
    public TimeOnly JamMulai { get; set; }
    public TimeOnly JamSelesai { get; set; }
    public string Metode { get; set; } = string.Empty;
    public string Lokasi { get; set; } = string.Empty;
    public string Topik { get; set; } = string.Empty;
    public string Deskripsi { get; set; } = string.Empty;
    public DateTime TanggalPengajuan { get; set; }
    public string StatusKonsultasi { get; set; } = string.Empty;
    public string? AlasanPenolakan { get; set; }
    public string? CatatanDosen { get; set; }
    public DateTime? WaktuCheckIn { get; set; }
    public double? LatitudeCheckIn { get; set; }
    public double? LongitudeCheckIn { get; set; }
    public double? AkurasiLokasi { get; set; }
}

public class CreateKonsultasiRequest
{
    public int JadwalKonsultasiId { get; set; }
    public int MahasiswaId { get; set; }
    [Required, StringLength(150)] public string Topik { get; set; } = string.Empty;
    [Required, StringLength(1000)] public string Deskripsi { get; set; } = string.Empty;
}

public class CheckInRequest
{
    public DateTime WaktuCheckIn { get; set; } = DateTime.Now;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? AkurasiLokasi { get; set; }
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string NamaLengkap { get; set; } = string.Empty;
    public string Role { get; set; } = "Mahasiswa";
    public int? MahasiswaId { get; set; }
    public int? DosenId { get; set; }
}

public class AuthResponse
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string NamaLengkap { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? MahasiswaId { get; set; }
    public int? DosenId { get; set; }
}

public class DemoAccountDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = "123456";
    public string NamaLengkap { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Keterangan { get; set; } = string.Empty;
}