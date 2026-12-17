using AcademicApi.Data;
using AcademicApi.DTOs;
using AcademicApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Controllers;

[ApiController]
public class KonsultasiController : ControllerBase
{
    private readonly AppDbContext _context;
    public KonsultasiController(AppDbContext context) => _context = context;

    [HttpGet("api/konsultasi/{id:int}")]
    public async Task<ActionResult<KonsultasiDto>> GetById(int id)
    {
        var k = await QueryWithIncludes().FirstOrDefaultAsync(x => x.KonsultasiId == id);
        if (k == null) return NotFound(new { message = "Konsultasi tidak ditemukan." });
        return MapDto(k);
    }

    [HttpGet("api/mahasiswa/{mahasiswaId:int}/konsultasi")]
    public async Task<ActionResult<List<KonsultasiDto>>> GetByMahasiswa(int mahasiswaId)
    {
        var list = await QueryWithIncludes()
            .Where(k => k.MahasiswaId == mahasiswaId)
            .OrderByDescending(k => k.TanggalPengajuan)
            .ToListAsync();
        return list.Select(MapDto).ToList();
    }

    [HttpGet("api/dosen/{dosenId:int}/konsultasi")]
    public async Task<ActionResult<List<KonsultasiDto>>> GetByDosen(int dosenId)
    {
        var list = await QueryWithIncludes()
            .Where(k => k.JadwalKonsultasi != null && k.JadwalKonsultasi.DosenId == dosenId)
            .OrderByDescending(k => k.TanggalPengajuan)
            .ToListAsync();
        return list.Select(MapDto).ToList();
    }

    [HttpPost("api/konsultasi")]
    public async Task<ActionResult<KonsultasiDto>> Create(CreateKonsultasiRequest req)
    {
        var mhs = await _context.Mahasiswa.FindAsync(req.MahasiswaId);
        if (mhs == null) return BadRequest(new { message = "Mahasiswa tidak ditemukan." });

        var jadwal = await _context.JadwalKonsultasi.Include(j => j.Konsultasi)
            .FirstOrDefaultAsync(j => j.JadwalKonsultasiId == req.JadwalKonsultasiId);
        if (jadwal == null) return NotFound(new { message = "Jadwal konsultasi tidak ditemukan." });

        if (jadwal.DosenId != mhs.DosenId)
            return BadRequest(new { message = "Mahasiswa hanya boleh memilih jadwal milik dosen walinya." });

        if (jadwal.StatusJadwal != "Tersedia" || jadwal.Konsultasi != null)
            return Conflict(new { message = "Jadwal konsultasi sudah dipilih mahasiswa lain." });

        var entity = new Konsultasi
        {
            JadwalKonsultasiId = req.JadwalKonsultasiId,
            MahasiswaId = req.MahasiswaId,
            Topik = req.Topik,
            Deskripsi = req.Deskripsi,
            TanggalPengajuan = DateTime.Now,
            StatusKonsultasi = "Diajukan"
        };

        jadwal.StatusJadwal = "Dipesan";
        _context.Konsultasi.Add(entity);
        await _context.SaveChangesAsync();

        var full = await QueryWithIncludes().FirstAsync(x => x.KonsultasiId == entity.KonsultasiId);
        return CreatedAtAction(nameof(GetById), new { id = entity.KonsultasiId }, MapDto(full));
    }

    [HttpPut("api/konsultasi/{id:int}")]
    public async Task<IActionResult> UpdateTopik(int id, UpdateKonsultasiRequest req)
    {
        var k = await _context.Konsultasi.FindAsync(id);
        if (k == null) return NotFound(new { message = "Konsultasi tidak ditemukan." });
        if (k.StatusKonsultasi != "Diajukan")
            return BadRequest(new { message = "Topik hanya dapat diubah sebelum disetujui." });

        k.Topik = req.Topik;
        k.Deskripsi = req.Deskripsi;
        await _context.SaveChangesAsync();
        return Ok(new { message = "Topik konsultasi diperbarui." });
    }

    [HttpPut("api/konsultasi/{id:int}/setujui")]
    public async Task<IActionResult> Setujui(int id)
    {
        var k = await _context.Konsultasi.FindAsync(id);
        if (k == null) return NotFound(new { message = "Konsultasi tidak ditemukan." });
        if (k.StatusKonsultasi != "Diajukan")
            return BadRequest(new { message = "Hanya status Diajukan yang dapat disetujui." });

        k.StatusKonsultasi = "Disetujui";
        await _context.SaveChangesAsync();
        return Ok(new { message = "Konsultasi disetujui." });
    }

    [HttpPut("api/konsultasi/{id:int}/tolak")]
    public async Task<IActionResult> Tolak(int id, TolakKonsultasiRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.AlasanPenolakan))
            return BadRequest(new { message = "Alasan penolakan wajib diisi." });

        var k = await _context.Konsultasi.FindAsync(id);
        if (k == null) return NotFound(new { message = "Konsultasi tidak ditemukan." });
        if (k.StatusKonsultasi != "Diajukan")
            return BadRequest(new { message = "Hanya status Diajukan yang dapat ditolak." });

        k.StatusKonsultasi = "Ditolak";
        k.AlasanPenolakan = req.AlasanPenolakan;
        await _context.SaveChangesAsync();
        return Ok(new { message = "Konsultasi ditolak." });
    }

    [HttpPut("api/konsultasi/{id:int}/selesaikan")]
    public async Task<IActionResult> Selesaikan(int id, SelesaikanKonsultasiRequest req)
    {
        var k = await _context.Konsultasi.FindAsync(id);
        if (k == null) return NotFound(new { message = "Konsultasi tidak ditemukan." });
        if (k.StatusKonsultasi != "Disetujui")
            return BadRequest(new { message = "Hanya status Disetujui yang dapat diselesaikan." });

        k.CatatanDosen = req.CatatanDosen;
        k.StatusKonsultasi = "Selesai";
        await _context.SaveChangesAsync();
        return Ok(new { message = "Konsultasi selesai." });
    }

    [HttpPut("api/konsultasi/{id:int}/batalkan")]
    public async Task<IActionResult> Batalkan(int id)
    {
        var k = await _context.Konsultasi.Include(x => x.JadwalKonsultasi)
            .FirstOrDefaultAsync(x => x.KonsultasiId == id);
        if (k == null) return NotFound(new { message = "Konsultasi tidak ditemukan." });
        if (k.StatusKonsultasi is not ("Diajukan" or "Disetujui"))
            return BadRequest(new { message = "Status final tidak dapat dibatalkan." });

        k.StatusKonsultasi = "Dibatalkan";
        if (k.JadwalKonsultasi != null) k.JadwalKonsultasi.StatusJadwal = "Dibatalkan";
        await _context.SaveChangesAsync();
        return Ok(new { message = "Konsultasi dibatalkan." });
    }

    [HttpPost("api/konsultasi/{id:int}/check-in")]
    public async Task<IActionResult> CheckIn(int id, CheckInRequest req)
    {
        var k = await _context.Konsultasi.Include(x => x.JadwalKonsultasi)
            .FirstOrDefaultAsync(x => x.KonsultasiId == id);
        if (k == null) return NotFound(new { message = "Konsultasi tidak ditemukan." });
        if (k.StatusKonsultasi != "Disetujui")
            return BadRequest(new { message = "Check-in hanya untuk konsultasi berstatus Disetujui." });
        if (k.JadwalKonsultasi?.Metode != "TatapMuka")
            return BadRequest(new { message = "Check-in hanya untuk konsultasi TatapMuka." });
        if (k.WaktuCheckIn.HasValue)
            return Conflict(new { message = "Check-in hanya dapat dilakukan satu kali." });
        if (req.Latitude is < -90 or > 90)
            return BadRequest(new { message = "Latitude harus antara -90 dan 90." });
        if (req.Longitude is < -180 or > 180)
            return BadRequest(new { message = "Longitude harus antara -180 dan 180." });
        if (req.AkurasiLokasi.HasValue && req.AkurasiLokasi.Value <= 0)
            return BadRequest(new { message = "Akurasi lokasi harus lebih besar dari 0." });

        k.WaktuCheckIn = req.WaktuCheckIn;
        k.LatitudeCheckIn = req.Latitude;
        k.LongitudeCheckIn = req.Longitude;
        k.AkurasiLokasi = req.AkurasiLokasi;
        await _context.SaveChangesAsync();
        return Ok(new { message = "Check-in berhasil dicatat." });
    }

    private IQueryable<Konsultasi> QueryWithIncludes() =>
        _context.Konsultasi.AsNoTracking()
            .Include(k => k.Mahasiswa)
            .Include(k => k.JadwalKonsultasi!)
            .ThenInclude(j => j.Dosen);

    private static KonsultasiDto MapDto(Konsultasi k) => new()
    {
        KonsultasiId = k.KonsultasiId,
        JadwalKonsultasiId = k.JadwalKonsultasiId,
        MahasiswaId = k.MahasiswaId,
        NamaMahasiswa = k.Mahasiswa?.NamaMahasiswa ?? "",
        NimMahasiswa = k.Mahasiswa?.Nim ?? "",
        DosenId = k.JadwalKonsultasi?.DosenId ?? 0,
        NamaDosen = k.JadwalKonsultasi?.Dosen?.NamaDosen ?? "",
        Tanggal = k.JadwalKonsultasi?.Tanggal ?? default,
        JamMulai = k.JadwalKonsultasi?.JamMulai ?? default,
        JamSelesai = k.JadwalKonsultasi?.JamSelesai ?? default,
        Metode = k.JadwalKonsultasi?.Metode ?? "",
        Lokasi = k.JadwalKonsultasi?.Lokasi ?? "",
        Topik = k.Topik,
        Deskripsi = k.Deskripsi,
        TanggalPengajuan = k.TanggalPengajuan,
        StatusKonsultasi = k.StatusKonsultasi,
        AlasanPenolakan = k.AlasanPenolakan,
        CatatanDosen = k.CatatanDosen,
        WaktuCheckIn = k.WaktuCheckIn,
        LatitudeCheckIn = k.LatitudeCheckIn,
        LongitudeCheckIn = k.LongitudeCheckIn,
        AkurasiLokasi = k.AkurasiLokasi
    };
}