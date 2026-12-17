using System.Net.Http.Json;
using System.Text.Json;
using NamaProjectFrontend.DTO;

namespace RegisAkademic.Services;

public class ApiResult<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;

    public static ApiResult<T> Ok(T data) => new() { Success = true, Data = data };
    public static ApiResult<T> Fail(string msg) => new() { Success = false, ErrorMessage = msg };
}

public class PerwalianApiService
{
    private readonly HttpClient _http;
    public PerwalianApiService(HttpClient http) => _http = http;

    private static async Task<string> ReadErrorAsync(HttpResponseMessage resp)
    {
        try
        {
            var txt = await resp.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(txt)) return $"Error {(int)resp.StatusCode}";
            using var doc = JsonDocument.Parse(txt);
            if (doc.RootElement.TryGetProperty("message", out var m)) return m.GetString() ?? txt;
            if (doc.RootElement.TryGetProperty("title", out var t)) return t.GetString() ?? txt;
            return txt;
        }
        catch { return $"Error {(int)resp.StatusCode}"; }
    }

    public async Task<ApiResult<List<DosenDto>>> GetDosenAsync()
    {
        try { return ApiResult<List<DosenDto>>.Ok(await _http.GetFromJsonAsync<List<DosenDto>>("api/Dosen") ?? new()); }
        catch (Exception ex) { return ApiResult<List<DosenDto>>.Fail($"Gagal memuat dosen: {ex.Message}"); }
    }

    public async Task<ApiResult<List<MahasiswaDto>>> GetMahasiswaAsync()
    {
        try { return ApiResult<List<MahasiswaDto>>.Ok(await _http.GetFromJsonAsync<List<MahasiswaDto>>("api/Mahasiswa") ?? new()); }
        catch (Exception ex) { return ApiResult<List<MahasiswaDto>>.Fail($"Gagal memuat mahasiswa: {ex.Message}"); }
    }

    public async Task<ApiResult<List<JadwalKonsultasiDto>>> GetJadwalByDosenAsync(int dosenId)
    {
        try { return ApiResult<List<JadwalKonsultasiDto>>.Ok(await _http.GetFromJsonAsync<List<JadwalKonsultasiDto>>($"api/dosen/{dosenId}/jadwal-konsultasi") ?? new()); }
        catch (Exception ex) { return ApiResult<List<JadwalKonsultasiDto>>.Fail(ex.Message); }
    }

    public async Task<ApiResult<List<JadwalKonsultasiDto>>> GetJadwalTersediaAsync(int dosenId)
    {
        try { return ApiResult<List<JadwalKonsultasiDto>>.Ok(await _http.GetFromJsonAsync<List<JadwalKonsultasiDto>>($"api/dosen/{dosenId}/jadwal-konsultasi/tersedia") ?? new()); }
        catch (Exception ex) { return ApiResult<List<JadwalKonsultasiDto>>.Fail(ex.Message); }
    }

    public async Task<ApiResult<bool>> CreateJadwalAsync(CreateJadwalRequest req)
    {
        try
        {
            var r = await _http.PostAsJsonAsync("api/jadwal-konsultasi", req);
            return r.IsSuccessStatusCode ? ApiResult<bool>.Ok(true) : ApiResult<bool>.Fail(await ReadErrorAsync(r));
        }
        catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
    }

    public async Task<ApiResult<bool>> UpdateJadwalAsync(int id, CreateJadwalRequest req)
    {
        try
        {
            var r = await _http.PutAsJsonAsync($"api/jadwal-konsultasi/{id}", req);
            return r.IsSuccessStatusCode ? ApiResult<bool>.Ok(true) : ApiResult<bool>.Fail(await ReadErrorAsync(r));
        }
        catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
    }

    public async Task<ApiResult<bool>> DeleteJadwalAsync(int id)
    {
        try
        {
            var r = await _http.DeleteAsync($"api/jadwal-konsultasi/{id}");
            return r.IsSuccessStatusCode ? ApiResult<bool>.Ok(true) : ApiResult<bool>.Fail(await ReadErrorAsync(r));
        }
        catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
    }

    public async Task<ApiResult<KonsultasiDto>> GetKonsultasiByIdAsync(int id)
    {
        try
        {
            var res = await _http.GetFromJsonAsync<KonsultasiDto>($"api/konsultasi/{id}");
            return res == null ? ApiResult<KonsultasiDto>.Fail("Tidak ditemukan.") : ApiResult<KonsultasiDto>.Ok(res);
        }
        catch (Exception ex) { return ApiResult<KonsultasiDto>.Fail(ex.Message); }
    }

    public async Task<ApiResult<List<KonsultasiDto>>> GetKonsultasiByMahasiswaAsync(int mhsId)
    {
        try { return ApiResult<List<KonsultasiDto>>.Ok(await _http.GetFromJsonAsync<List<KonsultasiDto>>($"api/mahasiswa/{mhsId}/konsultasi") ?? new()); }
        catch (Exception ex) { return ApiResult<List<KonsultasiDto>>.Fail(ex.Message); }
    }

    public async Task<ApiResult<List<KonsultasiDto>>> GetKonsultasiByDosenAsync(int dosenId)
    {
        try { return ApiResult<List<KonsultasiDto>>.Ok(await _http.GetFromJsonAsync<List<KonsultasiDto>>($"api/dosen/{dosenId}/konsultasi") ?? new()); }
        catch (Exception ex) { return ApiResult<List<KonsultasiDto>>.Fail(ex.Message); }
    }

    public async Task<ApiResult<bool>> AjukanKonsultasiAsync(CreateKonsultasiRequest req)
    {
        try
        {
            var r = await _http.PostAsJsonAsync("api/konsultasi", req);
            return r.IsSuccessStatusCode ? ApiResult<bool>.Ok(true) : ApiResult<bool>.Fail(await ReadErrorAsync(r));
        }
        catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
    }

    public async Task<ApiResult<bool>> SetujuiAsync(int id)
    {
        try
        {
            var r = await _http.PutAsync($"api/konsultasi/{id}/setujui", null);
            return r.IsSuccessStatusCode ? ApiResult<bool>.Ok(true) : ApiResult<bool>.Fail(await ReadErrorAsync(r));
        }
        catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
    }

    public async Task<ApiResult<bool>> TolakAsync(int id, string alasan)
    {
        try
        {
            var r = await _http.PutAsJsonAsync($"api/konsultasi/{id}/tolak", new { AlasanPenolakan = alasan });
            return r.IsSuccessStatusCode ? ApiResult<bool>.Ok(true) : ApiResult<bool>.Fail(await ReadErrorAsync(r));
        }
        catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
    }

    public async Task<ApiResult<bool>> SelesaikanAsync(int id, string catatan)
    {
        try
        {
            var r = await _http.PutAsJsonAsync($"api/konsultasi/{id}/selesaikan", new { CatatanDosen = catatan });
            return r.IsSuccessStatusCode ? ApiResult<bool>.Ok(true) : ApiResult<bool>.Fail(await ReadErrorAsync(r));
        }
        catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
    }

    public async Task<ApiResult<bool>> BatalkanAsync(int id)
    {
        try
        {
            var r = await _http.PutAsync($"api/konsultasi/{id}/batalkan", null);
            return r.IsSuccessStatusCode ? ApiResult<bool>.Ok(true) : ApiResult<bool>.Fail(await ReadErrorAsync(r));
        }
        catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
    }

    public async Task<ApiResult<bool>> CheckInAsync(int id, CheckInRequest req)
    {
        try
        {
            var r = await _http.PostAsJsonAsync($"api/konsultasi/{id}/check-in", req);
            return r.IsSuccessStatusCode ? ApiResult<bool>.Ok(true) : ApiResult<bool>.Fail(await ReadErrorAsync(r));
        }
        catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
    }

    public async Task<(AuthResponse? Data, string? Error)> LoginAsync(LoginRequest req)
    {
        try
        {
            var res = await _http.PostAsJsonAsync("api/auth/login", req);
            if (!res.IsSuccessStatusCode)
                return (null, await ReadErrorAsync(res));

            var data = await res.Content.ReadFromJsonAsync<AuthResponse>();
            return (data, null);
        }
        catch (Exception ex)
        {
            return (null, $"Gagal terhubung ke server: {ex.Message}");
        }
    }

    public async Task<(AuthResponse? Data, string? Error)> RegisterAsync(RegisterRequest req)
    {
        try
        {
            var res = await _http.PostAsJsonAsync("api/auth/register", req);
            if (!res.IsSuccessStatusCode)
                return (null, await ReadErrorAsync(res));

            var data = await res.Content.ReadFromJsonAsync<AuthResponse>();
            return (data, null);
        }
        catch (Exception ex)
        {
            return (null, $"Gagal terhubung ke server: {ex.Message}");
        }
    }
    public async Task<List<DemoAccountDto>> GetDemoAccountsAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<List<DemoAccountDto>>("api/auth/demo-accounts") ?? new();
        }
        catch
        {
            return new();
        }
    }
}