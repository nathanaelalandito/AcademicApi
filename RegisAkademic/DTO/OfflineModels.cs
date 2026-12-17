namespace NamaProjectFrontend.DTO;

public class DraftKonsultasi
{
    public int LocalId { get; set; }
    public int MahasiswaId { get; set; }
    public int? JadwalKonsultasiId { get; set; }
    public string Topik { get; set; } = string.Empty;
    public string Deskripsi { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}

public class SyncQueueItem
{
    public int LocalId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string Operation { get; set; } = "POST";
    public string PayloadJson { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string SyncStatus { get; set; } = "Pending";
    public int RetryCount { get; set; }
    public string? LastError { get; set; }
}

public class LocationResult
{
    public bool Success { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? Accuracy { get; set; }
    public string? ErrorMessage { get; set; }
}