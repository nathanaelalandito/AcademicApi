using System.ComponentModel.DataAnnotations;

namespace AcademicApi.DTOs;

public class JadwalKonsultasiDto
{
    public int JadwalKonsultasiId { get; set; }
    public int DosenId { get; set; }
    public string NamaDosen { get; set; } = string.Empty;
    public DateOnly Tanggal { get; set; }
    public TimeOnly JamMulai { get; set; }
    public TimeOnly JamSelesai { get; set; }
    public string Metode { get; set; } = string.Empty;
    public string Lokasi { get; set; } = string.Empty;
    public string? Keterangan { get; set; }
    public string StatusJadwal { get; set; } = string.Empty;
}

public class CreateJadwalRequest
{
    public int DosenId { get; set; }
    [Required] public DateOnly Tanggal { get; set; }
    [Required] public TimeOnly JamMulai { get; set; }
    [Required] public TimeOnly JamSelesai { get; set; }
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

public class UpdateKonsultasiRequest
{
    [Required, StringLength(150)] public string Topik { get; set; } = string.Empty;
    [Required, StringLength(1000)] public string Deskripsi { get; set; } = string.Empty;
}

public class TolakKonsultasiRequest
{
    [Required, StringLength(500)] public string AlasanPenolakan { get; set; } = string.Empty;
}

public class SelesaikanKonsultasiRequest
{
    [Required, StringLength(1000)] public string CatatanDosen { get; set; } = string.Empty;
}

public class CheckInRequest
{
    public DateTime WaktuCheckIn { get; set; } = DateTime.Now;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? AkurasiLokasi { get; set; }
}