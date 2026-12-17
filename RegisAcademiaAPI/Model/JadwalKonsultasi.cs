using System.ComponentModel.DataAnnotations;

namespace AcademicApi.Models;

public class JadwalKonsultasi
{
    public int JadwalKonsultasiId { get; set; }
    public int DosenId { get; set; }
    public Dosen? Dosen { get; set; }

    [Required]
    public DateOnly Tanggal { get; set; }

    [Required]
    public TimeOnly JamMulai { get; set; }

    [Required]
    public TimeOnly JamSelesai { get; set; }

    [Required, StringLength(20)]
    public string Metode { get; set; } = "TatapMuka"; // TatapMuka atau Online

    [Required, StringLength(200)]
    public string Lokasi { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Keterangan { get; set; }

    [Required, StringLength(20)]
    public string StatusJadwal { get; set; } = "Tersedia"; // Tersedia, Dipesan, Dibatalkan

    public Konsultasi? Konsultasi { get; set; }
}