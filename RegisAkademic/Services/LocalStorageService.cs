using System.Text.Json;
using NamaProjectFrontend.DTO;
using SQLite;

namespace RegisAkademic.Services;

public class CacheEntry
{
    [PrimaryKey] public string CacheKey { get; set; } = string.Empty;
    public string JsonValue { get; set; } = string.Empty;
}

public class DraftEntity
{
    [PrimaryKey, AutoIncrement] public int LocalId { get; set; }
    public int MahasiswaId { get; set; }
    public int? JadwalKonsultasiId { get; set; }
    public string Topik { get; set; } = string.Empty;
    public string Deskripsi { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}

public class SyncQueueEntity
{
    [PrimaryKey, AutoIncrement] public int LocalId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string Operation { get; set; } = "POST";
    public string PayloadJson { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string SyncStatus { get; set; } = "Pending";
    public int RetryCount { get; set; }
    public string? LastError { get; set; }
}

public class LocalStorageService
{
    private SQLiteAsyncConnection? _db;

    private async Task<SQLiteAsyncConnection> GetDbAsync()
    {
        if (_db != null) return _db;
        var path = Path.Combine(FileSystem.AppDataDirectory, "perwalian_local.db3");
        _db = new SQLiteAsyncConnection(path);
        await _db.CreateTableAsync<CacheEntry>();
        await _db.CreateTableAsync<DraftEntity>();
        await _db.CreateTableAsync<SyncQueueEntity>();
        return _db;
    }

    public async Task SaveCachedJadwalAsync(int dosenId, List<JadwalKonsultasiDto> items)
    {
        var db = await GetDbAsync();
        await db.InsertOrReplaceAsync(new CacheEntry { CacheKey = $"jadwal_{dosenId}", JsonValue = JsonSerializer.Serialize(items) });
    }

    public async Task<List<JadwalKonsultasiDto>?> GetCachedJadwalAsync(int dosenId)
    {
        var db = await GetDbAsync();
        var row = await db.FindAsync<CacheEntry>($"jadwal_{dosenId}");
        return row == null ? null : JsonSerializer.Deserialize<List<JadwalKonsultasiDto>>(row.JsonValue);
    }

    public async Task SaveCachedKonsultasiAsync(int mahasiswaId, List<KonsultasiDto> items)
    {
        var db = await GetDbAsync();
        await db.InsertOrReplaceAsync(new CacheEntry { CacheKey = $"konsultasi_{mahasiswaId}", JsonValue = JsonSerializer.Serialize(items) });
    }

    public async Task<List<KonsultasiDto>?> GetCachedKonsultasiAsync(int mahasiswaId)
    {
        var db = await GetDbAsync();
        var row = await db.FindAsync<CacheEntry>($"konsultasi_{mahasiswaId}");
        return row == null ? null : JsonSerializer.Deserialize<List<KonsultasiDto>>(row.JsonValue);
    }

    public async Task<List<DraftKonsultasi>> GetDraftsAsync(int mahasiswaId)
    {
        var db = await GetDbAsync();
        var rows = await db.Table<DraftEntity>().Where(x => x.MahasiswaId == mahasiswaId).ToListAsync();
        return rows.Select(x => new DraftKonsultasi
        {
            LocalId = x.LocalId,
            MahasiswaId = x.MahasiswaId,
            JadwalKonsultasiId = x.JadwalKonsultasiId,
            Topik = x.Topik,
            Deskripsi = x.Deskripsi,
            UpdatedAt = x.UpdatedAt
        }).ToList();
    }

    public async Task SaveDraftAsync(DraftKonsultasi draft)
    {
        var db = await GetDbAsync();
        var entity = new DraftEntity
        {
            LocalId = draft.LocalId,
            MahasiswaId = draft.MahasiswaId,
            JadwalKonsultasiId = draft.JadwalKonsultasiId,
            Topik = draft.Topik,
            Deskripsi = draft.Deskripsi,
            UpdatedAt = draft.UpdatedAt
        };
        if (entity.LocalId > 0) await db.UpdateAsync(entity);
        else await db.InsertAsync(entity);
    }

    public async Task DeleteDraftAsync(int localId)
    {
        var db = await GetDbAsync();
        await db.DeleteAsync<DraftEntity>(localId);
    }

    public async Task<List<SyncQueueItem>> GetSyncQueueAsync()
    {
        var db = await GetDbAsync();
        var rows = await db.Table<SyncQueueEntity>().OrderByDescending(x => x.CreatedAt).ToListAsync();
        return rows.Select(x => new SyncQueueItem
        {
            LocalId = x.LocalId,
            EntityType = x.EntityType,
            EntityId = x.EntityId,
            Operation = x.Operation,
            PayloadJson = x.PayloadJson,
            CreatedAt = x.CreatedAt,
            SyncStatus = x.SyncStatus,
            RetryCount = x.RetryCount,
            LastError = x.LastError
        }).ToList();
    }

    public async Task AddSyncQueueItemAsync(SyncQueueItem item)
    {
        var db = await GetDbAsync();
        await db.InsertAsync(new SyncQueueEntity
        {
            EntityType = item.EntityType,
            EntityId = item.EntityId,
            Operation = item.Operation,
            PayloadJson = item.PayloadJson,
            CreatedAt = item.CreatedAt,
            SyncStatus = item.SyncStatus,
            RetryCount = item.RetryCount,
            LastError = item.LastError
        });
    }

    public async Task UpdateSyncQueueItemAsync(SyncQueueItem item)
    {
        var db = await GetDbAsync();
        await db.UpdateAsync(new SyncQueueEntity
        {
            LocalId = item.LocalId,
            EntityType = item.EntityType,
            EntityId = item.EntityId,
            Operation = item.Operation,
            PayloadJson = item.PayloadJson,
            CreatedAt = item.CreatedAt,
            SyncStatus = item.SyncStatus,
            RetryCount = item.RetryCount,
            LastError = item.LastError
        });
    }
}