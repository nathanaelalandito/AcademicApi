using AcademicApi.Data;
using AcademicApi.DTOs;
using AcademicApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Controllers;

[ApiController]
public class JadwalKonsultasiController : ControllerBase
{
    private readonly AppDbContext _context;
    public JadwalKonsultasiController(AppDbContext context) => _context = context;

    [HttpGet("api/jadwal-konsultasi")]
    public async Task<ActionResult<List<JadwalKonsultasiDto>>> GetAll()
    {
        return await _context.JadwalKonsultasi
            .AsNoTracking()
            .Include(j => j.Dosen)
            .OrderBy(j => j.Tanggal).ThenBy(j => j.JamMulai)
            .Select(j => MapDto(j))
            .ToListAsync();
    }

    [HttpGet("api/jadwal-konsultasi/{id:int}")]
    public async Task<ActionResult<JadwalKonsultasiDto>> GetById(int id)
    {
        var j = await _context.JadwalKonsultasi.AsNoTracking().Include(x => x.Dosen)
            .FirstOrDefaultAsync(x => x.JadwalKonsultasiId == id);
        if (j == null) return NotFound(new { message = "Jadwal konsultasi tidak ditemukan." });
        return MapDto(j);
    }

    [HttpGet("api/dosen/{dosenId:int}/jadwal-konsultasi")]
    public async Task<ActionResult<List<JadwalKonsultasiDto>>> GetByDosen(int dosenId)
    {
        return await _context.JadwalKonsultasi
            .AsNoTracking()
            .Include(j => j.Dosen)
            .Where(j => j.DosenId == dosenId)
            .OrderBy(j => j.Tanggal).ThenBy(j => j.JamMulai)
            .Select(j => MapDto(j))
            .ToListAsync();
    }

    [HttpGet("api/dosen/{dosenId:int}/jadwal-konsultasi/tersedia")]
    public async Task<ActionResult<List<JadwalKonsultasiDto>>> GetTersediaByDosen(int dosenId)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return await _context.JadwalKonsultasi
            .AsNoTracking()
            .Include(j => j.Dosen)
            .Where(j => j.DosenId == dosenId && j.StatusJadwal == "Tersedia" && j.Tanggal >= today)
            .OrderBy(j => j.Tanggal).ThenBy(j => j.JamMulai)
            .Select(j => MapDto(j))
            .ToListAsync();
    }

    [HttpPost("api/jadwal-konsultasi")]
    public async Task<ActionResult<JadwalKonsultasiDto>> Create(CreateJadwalRequest req)
    {
        var err = ValidateJadwal(req);
        if (err != null) return BadRequest(new { message = err });

        if (!await _context.Dosen.AnyAsync(d => d.DosenId == req.DosenId))
            return BadRequest(new { message = "Dosen tidak ditemukan." });

        var entity = new JadwalKonsultasi
        {
            DosenId = req.DosenId,
            Tanggal = req.Tanggal,
            JamMulai = req.JamMulai,
            JamSelesai = req.JamSelesai,
            Metode = req.Metode,
            Lokasi = req.Lokasi,
            Keterangan = req.Keterangan,
            StatusJadwal = "Tersedia"
        };

        _context.JadwalKonsultasi.Add(entity);
        await _context.SaveChangesAsync();
        await _context.Entry(entity).Reference(x => x.Dosen).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = entity.JadwalKonsultasiId }, MapDto(entity));
    }

    [HttpPut("api/jadwal-konsultasi/{id:int}")]
    public async Task<IActionResult> Update(int id, CreateJadwalRequest req)
    {
        var entity = await _context.JadwalKonsultasi.Include(j => j.Konsultasi)
            .FirstOrDefaultAsync(j => j.JadwalKonsultasiId == id);
        if (entity == null) return NotFound(new { message = "Jadwal tidak ditemukan." });

        if (entity.StatusJadwal != "Tersedia" || entity.Konsultasi != null)
            return Conflict(new { message = "Jadwal yang sudah dipilih mahasiswa tidak dapat diubah." });

        var err = ValidateJadwal(req);
        if (err != null) return BadRequest(new { message = err });

        entity.Tanggal = req.Tanggal;
        entity.JamMulai = req.JamMulai;
        entity.JamSelesai = req.JamSelesai;
        entity.Metode = req.Metode;
        entity.Lokasi = req.Lokasi;
        entity.Keterangan = req.Keterangan;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Jadwal berhasil diperbarui." });
    }

    [HttpDelete("api/jadwal-konsultasi/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.JadwalKonsultasi.Include(j => j.Konsultasi)
            .FirstOrDefaultAsync(j => j.JadwalKonsultasiId == id);
        if (entity == null) return NotFound(new { message = "Jadwal tidak ditemukan." });

        if (entity.Konsultasi != null || entity.StatusJadwal == "Dipesan")
            return Conflict(new { message = "Jadwal yang sudah memiliki konsultasi tidak boleh dihapus." });

        _context.JadwalKonsultasi.Remove(entity);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Jadwal berhasil dihapus." });
    }

    private static string? ValidateJadwal(CreateJadwalRequest req)
    {
        if (req.Tanggal.ToDateTime(req.JamMulai) < DateTime.Now)
            return "Jadwal tidak boleh dibuat pada waktu yang sudah lewat.";
        if (req.JamSelesai <= req.JamMulai)
            return "Jam selesai harus lebih akhir daripada jam mulai.";
        if (req.Metode is not ("TatapMuka" or "Online"))
            return "Metode harus TatapMuka atau Online.";
        return null;
    }

    private static JadwalKonsultasiDto MapDto(JadwalKonsultasi j) => new()
    {
        JadwalKonsultasiId = j.JadwalKonsultasiId,
        DosenId = j.DosenId,
        NamaDosen = j.Dosen?.NamaDosen ?? "",
        Tanggal = j.Tanggal,
        JamMulai = j.JamMulai,
        JamSelesai = j.JamSelesai,
        Metode = j.Metode,
        Lokasi = j.Lokasi,
        Keterangan = j.Keterangan,
        StatusJadwal = j.StatusJadwal
    };
}