using System.Security.Cryptography;
using System.Text;
using AcademicApi.Data;
using AcademicApi.DTOs;
using AcademicApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Username dan password wajib diisi.");

            var username = req.Username.Trim().ToLower();
            var hash = HashPassword(req.Password);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username.ToLower() == username && u.PasswordHash == hash);

            if (user == null)
                return Unauthorized("Username atau password salah.");

            return Ok(new AuthResponse
            {
                UserId = user.Id,
                Username = user.Username,
                NamaLengkap = user.NamaLengkap,
                Role = user.Role,
                MahasiswaId = user.MahasiswaId,
                DosenId = user.DosenId
            });
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Username dan password wajib diisi.");

            var username = req.Username.Trim().ToLower();
            var exists = await _context.Users.AnyAsync(u => u.Username.ToLower() == username);
            if (exists)
                return Conflict("Username sudah terdaftar.");

            if (req.Role == "Mahasiswa" && req.MahasiswaId == null)
                return BadRequest("Pilih profil Mahasiswa terlebih dahulu.");
            if (req.Role == "Dosen" && req.DosenId == null)
                return BadRequest("Pilih profil Dosen terlebih dahulu.");

            var user = new AppUser
            {
                Username = req.Username.Trim(),
                PasswordHash = HashPassword(req.Password),
                NamaLengkap = string.IsNullOrWhiteSpace(req.NamaLengkap) ? req.Username.Trim() : req.NamaLengkap.Trim(),
                Role = req.Role,
                MahasiswaId = req.Role == "Mahasiswa" ? req.MahasiswaId : null,
                DosenId = req.Role == "Dosen" ? req.DosenId : null
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new AuthResponse
            {
                UserId = user.Id,
                Username = user.Username,
                NamaLengkap = user.NamaLengkap,
                Role = user.Role,
                MahasiswaId = user.MahasiswaId,
                DosenId = user.DosenId
            });
        }
        [HttpGet("demo-accounts")]
        public async Task<ActionResult<List<DemoAccountDto>>> GetDemoAccounts()
        {
            var dosenList = await _context.Dosen.OrderBy(d => d.DosenId).ToListAsync();
            var mhsList = await _context.Mahasiswa.OrderBy(m => m.MahasiswaId).ToListAsync();
            var dosenMap = dosenList.ToDictionary(d => d.DosenId, d => d.NamaDosen);

            var result = new List<DemoAccountDto>();

            // 1. Sinkronkan akun Petugas
            await UpsertUser("petugas", "Petugas Akademik", "Petugas", null, null);
            result.Add(new DemoAccountDto
            {
                Username = "petugas",
                Password = "123456",
                NamaLengkap = "Petugas Akademik",
                Role = "Petugas",
                Keterangan = "Kelola Master & Pembagian Dosen Wali"
            });

            // 2. Sinkronkan semua Dosen dari database
            foreach (var d in dosenList)
            {
                var uname = $"dosen{d.DosenId}";
                await UpsertUser(uname, d.NamaDosen, "Dosen", null, d.DosenId);
                var jmlBimbingan = mhsList.Count(m => m.DosenId == d.DosenId);
                result.Add(new DemoAccountDto
                {
                    Username = uname,
                    Password = "123456",
                    NamaLengkap = d.NamaDosen,
                    Role = "Dosen",
                    Keterangan = $"NIDN {d.Nidn} • {jmlBimbingan} mhs bimbingan"
                });
            }

            // 3. Sinkronkan semua Mahasiswa dari database
            foreach (var m in mhsList)
            {
                var uname = $"mhs{m.MahasiswaId}";
                await UpsertUser(uname, m.NamaMahasiswa, "Mahasiswa", m.MahasiswaId, null);
                var namaWali = dosenMap.TryGetValue(m.DosenId, out var w) ? w : "Belum ada wali";
                result.Add(new DemoAccountDto
                {
                    Username = uname,
                    Password = "123456",
                    NamaLengkap = m.NamaMahasiswa,
                    Role = "Mahasiswa",
                    Keterangan = $"NIM {m.Nim} • Wali: {namaWali}"
                });
            }

            await _context.SaveChangesAsync();
            return Ok(result);
        }

        private async Task UpsertUser(string username, string nama, string role, int? mhsId, int? dosenId)
        {
            var existing = await _context.Users.FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());
            if (existing == null)
            {
                _context.Users.Add(new AppUser
                {
                    Username = username,
                    PasswordHash = HashPassword("123456"),
                    NamaLengkap = nama,
                    Role = role,
                    MahasiswaId = mhsId,
                    DosenId = dosenId
                });
            }
            else
            {
                existing.NamaLengkap = nama;
                existing.Role = role;
                existing.MahasiswaId = mhsId;
                existing.DosenId = dosenId;
            }
        }
        private static string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }
    }
}