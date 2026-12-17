namespace AcademicApi.DTOs
{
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
        public string Role { get; set; } = "Mahasiswa"; // Mahasiswa | Dosen | Petugas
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
}