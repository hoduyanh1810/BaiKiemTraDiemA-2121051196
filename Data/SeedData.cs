using BaiKiemTra.Models;
using Microsoft.EntityFrameworkCore;

namespace BaiKiemTra.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        if (await context.SinhViens.AnyAsync()) return;

        var sinhViens = new[]
        {
            new SinhVien { MaSV = "SV001", HoTen = "Nguyễn Văn An", Lop = "CNTT-K17", Khoa = "Công nghệ thông tin", NgaySinh = new DateTime(2004, 3, 12), Email = "an.nv@example.com" },
            new SinhVien { MaSV = "SV002", HoTen = "Trần Thị Bình", Lop = "CNTT-K17", Khoa = "Công nghệ thông tin", NgaySinh = new DateTime(2004, 7, 21), Email = "binh.tt@example.com" },
            new SinhVien { MaSV = "SV003", HoTen = "Lê Minh Châu", Lop = "KHMT-K17", Khoa = "Công nghệ thông tin", NgaySinh = new DateTime(2003, 11, 5), Email = "chau.lm@example.com" },
            new SinhVien { MaSV = "SV004", HoTen = "Phạm Quốc Dũng", Lop = "CNTT-K18", Khoa = "Công nghệ thông tin", NgaySinh = new DateTime(2005, 1, 18), Email = "dung.pq@example.com" },
            new SinhVien { MaSV = "SV005", HoTen = "Võ Ngọc Hoa", Lop = "HTTT-K18", Khoa = "Hệ thống thông tin", NgaySinh = new DateTime(2005, 9, 9), Email = "hoa.vn@example.com" }
        };
        context.SinhViens.AddRange(sinhViens);

        var kyThi = new[]
        {
            new KyThiChuanDauRa { MaKyThi = "TNCS-01", TenKyThi = "Kỹ năng Tin học cơ bản lần 1", NgayThi = new DateTime(2026, 10, 15), DiemDat = 5.0, LoaiChungChi = "Tin học cơ bản" },
            new KyThiChuanDauRa { MaKyThi = "TNNC-01", TenKyThi = "Ứng dụng CNTT nâng cao", NgayThi = new DateTime(2026, 11, 20), DiemDat = 6.0, LoaiChungChi = "CNTT nâng cao" },
            new KyThiChuanDauRa { MaKyThi = "MOS-01", TenKyThi = "MOS Office chuyên sâu", NgayThi = new DateTime(2026, 12, 10), DiemDat = 7.0, LoaiChungChi = "MOS" }
        };
        context.KyThiChuanDauRas.AddRange(kyThi);
        await context.SaveChangesAsync();

        var results = new[]
        {
            new KetQuaThi { SinhVienId = sinhViens[0].Id, KyThiId = kyThi[0].Id, DiemLyThuyet = 7.5, DiemThucHanh = 8.0, DiemTongKet = 7.75, TrangThaiDat = "Đạt", SoChungChi = "TNCS-001", GhiChu = "Hoàn thành tốt" },
            new KetQuaThi { SinhVienId = sinhViens[1].Id, KyThiId = kyThi[0].Id, DiemLyThuyet = 6.0, DiemThucHanh = 4.5, DiemTongKet = 5.25, TrangThaiDat = "Đạt", GhiChu = "Đạt mức trung bình" },
            new KetQuaThi { SinhVienId = sinhViens[2].Id, KyThiId = kyThi[0].Id, DiemLyThuyet = 4.0, DiemThucHanh = 5.0, DiemTongKet = 4.5, TrangThaiDat = "Chưa đạt", GhiChu = "Cần thi lại" },
            new KetQuaThi { SinhVienId = sinhViens[3].Id, KyThiId = kyThi[1].Id, DiemLyThuyet = 7.0, DiemThucHanh = 6.5, DiemTongKet = 6.75, TrangThaiDat = "Đạt", SoChungChi = "TNNC-004" },
            new KetQuaThi { SinhVienId = sinhViens[4].Id, KyThiId = kyThi[1].Id, DiemLyThuyet = 5.5, DiemThucHanh = 5.0, DiemTongKet = 5.25, TrangThaiDat = "Chưa đạt", GhiChu = "Thi lại phần thực hành" }
        };
        context.KetQuaThis.AddRange(results);
        await context.SaveChangesAsync();
    }
}
