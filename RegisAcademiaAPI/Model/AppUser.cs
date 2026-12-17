using System.ComponentModel.DataAnnotations;

namespace AcademicApi.Models
{
    public class AppUser
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public string NamaLengkap { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Mahasiswa"; // "Mahasiswa", "Dosen", "Petugas"

        public int? MahasiswaId { get; set; }
        public int? DosenId { get; set; }
    }
}