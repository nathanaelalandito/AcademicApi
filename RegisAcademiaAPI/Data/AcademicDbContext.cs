using AcademicApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AcademicApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Dosen> Dosen => Set<Dosen>();
    public DbSet<Mahasiswa> Mahasiswa => Set<Mahasiswa>();
    public DbSet<JadwalKonsultasi> JadwalKonsultasi => Set<JadwalKonsultasi>();
    public DbSet<Konsultasi> Konsultasi => Set<Konsultasi>();
    public DbSet<AppUser> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Dosen>()
            .HasIndex(d => d.Nidn)
            .IsUnique();

        modelBuilder.Entity<Mahasiswa>()
            .HasIndex(m => m.Nim)
            .IsUnique();

        modelBuilder.Entity<Dosen>()
            .HasMany(d => d.MahasiswaBimbingan)
            .WithOne(m => m.DosenWali)
            .HasForeignKey(m => m.DosenId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<JadwalKonsultasi>()
            .HasOne(j => j.Dosen)
            .WithMany(d => d.JadwalKonsultasi)
            .HasForeignKey(j => j.DosenId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Konsultasi>()
            .HasOne(k => k.JadwalKonsultasi)
            .WithOne(j => j.Konsultasi)
            .HasForeignKey<Konsultasi>(k => k.JadwalKonsultasiId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Konsultasi>()
            .HasOne(k => k.Mahasiswa)
            .WithMany(m => m.KonsultasiList)
            .HasForeignKey(k => k.MahasiswaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Konsultasi>()
            .HasIndex(k => new { k.MahasiswaId, k.JadwalKonsultasiId })
            .IsUnique();
    }
}