using BaiKiemTra.Models;
using Microsoft.EntityFrameworkCore;

namespace BaiKiemTra.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<SinhVien> SinhViens => Set<SinhVien>();
    public DbSet<KyThiChuanDauRa> KyThiChuanDauRas => Set<KyThiChuanDauRa>();
    public DbSet<KetQuaThi> KetQuaThis => Set<KetQuaThi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SinhVien>(entity =>
        {
            entity.ToTable("SinhVien");
            entity.HasIndex(e => e.MaSV).IsUnique();
            entity.Property(e => e.MaSV).IsRequired().HasMaxLength(20);
            entity.Property(e => e.HoTen).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Lop).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Khoa).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
        });

        modelBuilder.Entity<KyThiChuanDauRa>(entity =>
        {
            entity.ToTable("KyThiChuanDauRa");
            entity.HasIndex(e => e.MaKyThi).IsUnique();
            entity.Property(e => e.MaKyThi).IsRequired().HasMaxLength(20);
            entity.Property(e => e.TenKyThi).IsRequired().HasMaxLength(150);
            entity.Property(e => e.DiemDat).HasDefaultValue(5.0);
        });

        modelBuilder.Entity<KetQuaThi>(entity =>
        {
            entity.ToTable("KetQuaThi");
            entity.HasIndex(e => new { e.SinhVienId, e.KyThiId }).IsUnique();

            entity.HasOne(e => e.SinhVien)
                .WithMany(s => s.KetQuaThis)
                .HasForeignKey(e => e.SinhVienId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.KyThi)
                .WithMany(k => k.KetQuaThis)
                .HasForeignKey(e => e.KyThiId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.DiemLyThuyet).HasPrecision(4, 2);
            entity.Property(e => e.DiemThucHanh).HasPrecision(4, 2);
            entity.Property(e => e.DiemTongKet).HasPrecision(4, 2);
        });
    }
}
