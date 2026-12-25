using System.Text;
using BaiKiemTra.Data;
using BaiKiemTra.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BaiKiemTra.Controllers;

public class KetQuaThiController : Controller
{
    private readonly ApplicationDbContext _context;
    private const int PageSize = 10;

    public KetQuaThiController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? keyword, int? kyThiId, string? trangThai, int page = 1)
    {
        if (page < 1) page = 1;
        var query = _context.KetQuaThis
            .AsNoTracking()
            .Include(k => k.SinhVien)
            .Include(k => k.KyThi)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var search = keyword.Trim();
            query = query.Where(k => k.SinhVien!.MaSV.Contains(search) || k.SinhVien.HoTen.Contains(search));
        }
        if (kyThiId.HasValue) query = query.Where(k => k.KyThiId == kyThiId.Value);
        if (!string.IsNullOrWhiteSpace(trangThai)) query = query.Where(k => k.TrangThaiDat == trangThai);

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);
        if (totalPages > 0 && page > totalPages) page = totalPages;

        var items = await query.OrderBy(k => k.SinhVien!.MaSV).ThenBy(k => k.KyThi!.NgayThi)
            .Skip((page - 1) * PageSize).Take(PageSize).ToListAsync();

        ViewData["Keyword"] = keyword;
        ViewData["KyThiId"] = kyThiId;
        ViewData["TrangThai"] = trangThai;
        ViewData["CurrentPage"] = page;
        ViewData["TotalPages"] = totalPages;
        ViewData["TotalItems"] = totalItems;
        ViewBag.KyThis = new SelectList(await _context.KyThiChuanDauRas.AsNoTracking().OrderBy(k => k.TenKyThi).ToListAsync(), "Id", "TenKyThi", kyThiId);
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.KetQuaThis.Include(k => k.SinhVien).Include(k => k.KyThi).AsNoTracking().FirstOrDefaultAsync(k => k.Id == id);
        return item == null ? NotFound() : View(item);
    }

    private async Task LoadSelectLists(int? sinhVienId = null, int? kyThiId = null)
    {
        ViewBag.SinhVienId = new SelectList(await _context.SinhViens.AsNoTracking().OrderBy(s => s.MaSV).ToListAsync(), "Id", "HoTen", sinhVienId);
        ViewBag.KyThiId = new SelectList(await _context.KyThiChuanDauRas.AsNoTracking().OrderBy(k => k.TenKyThi).ToListAsync(), "Id", "TenKyThi", kyThiId);
    }

    public async Task<IActionResult> Create()
    {
        await LoadSelectLists();
        return View(new KetQuaThi { DiemLyThuyet = 0, DiemThucHanh = 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KetQuaThi item)
    {
        if (await _context.KetQuaThis.AnyAsync(k => k.SinhVienId == item.SinhVienId && k.KyThiId == item.KyThiId))
            ModelState.AddModelError("KyThiId", "Sinh viên đã có kết quả cho kỳ thi này.");
        if (!ModelState.IsValid) { await LoadSelectLists(item.SinhVienId, item.KyThiId); return View(item); }

        var kyThi = await _context.KyThiChuanDauRas.FindAsync(item.KyThiId);
        UpdateScore(item, kyThi?.DiemDat ?? 5.0);
        _context.Add(item); await _context.SaveChangesAsync();
        TempData["Success"] = "Thêm kết quả thi thành công.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.KetQuaThis.FindAsync(id);
        if (item == null) return NotFound();
        await LoadSelectLists(item.SinhVienId, item.KyThiId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, KetQuaThi item)
    {
        if (id != item.Id) return NotFound();
        if (await _context.KetQuaThis.AnyAsync(k => k.Id != id && k.SinhVienId == item.SinhVienId && k.KyThiId == item.KyThiId))
            ModelState.AddModelError("KyThiId", "Sinh viên đã có kết quả cho kỳ thi này.");
        if (!ModelState.IsValid) { await LoadSelectLists(item.SinhVienId, item.KyThiId); return View(item); }

        var kyThi = await _context.KyThiChuanDauRas.FindAsync(item.KyThiId);
        UpdateScore(item, kyThi?.DiemDat ?? 5.0);
        _context.Update(item); await _context.SaveChangesAsync();
        TempData["Success"] = "Cập nhật kết quả thi thành công.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.KetQuaThis.Include(k => k.SinhVien).Include(k => k.KyThi).AsNoTracking().FirstOrDefaultAsync(k => k.Id == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.KetQuaThis.FindAsync(id);
        if (item != null) { _context.Remove(item); await _context.SaveChangesAsync(); TempData["Success"] = "Xóa kết quả thi thành công."; }
        return RedirectToAction(nameof(Index));
    }

    private static void UpdateScore(KetQuaThi item, double diemDat)
    {
        item.DiemTongKet = Math.Round((item.DiemLyThuyet + item.DiemThucHanh) / 2.0, 2);
        item.TrangThaiDat = item.DiemTongKet >= diemDat ? "Đạt" : "Chưa đạt";
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(IFormFile? file)
    {
        if (file == null || file.Length == 0) { TempData["Error"] = "Vui lòng chọn file CSV."; return RedirectToAction(nameof(Index)); }

        var count = 0;
        using var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8);
        var header = await reader.ReadLineAsync();
        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            if (string.IsNullOrWhiteSpace(line)) continue;
            var cols = line.Split(',');
            if (cols.Length < 4) continue;

            var sinhVien = await _context.SinhViens.FirstOrDefaultAsync(s => s.MaSV == cols[0].Trim());
            var kyThi = await _context.KyThiChuanDauRas.FirstOrDefaultAsync(k => k.MaKyThi == cols[1].Trim());
            if (sinhVien == null || kyThi == null) continue;
            if (await _context.KetQuaThis.AnyAsync(k => k.SinhVienId == sinhVien.Id && k.KyThiId == kyThi.Id)) continue;
            if (!double.TryParse(cols[2].Trim(), out var lyThuyet) || !double.TryParse(cols[3].Trim(), out var thucHanh)) continue;

            var item = new KetQuaThi
            {
                SinhVienId = sinhVien.Id,
                KyThiId = kyThi.Id,
                DiemLyThuyet = lyThuyet,
                DiemThucHanh = thucHanh,
                SoChungChi = cols.Length > 4 ? cols[4].Trim() : null,
                GhiChu = cols.Length > 5 ? cols[5].Trim() : null
            };
            UpdateScore(item, kyThi.DiemDat);
            _context.KetQuaThis.Add(item);
            count++;
        }
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã nhập {count} kết quả thi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Export(string? keyword, int? kyThiId, string? trangThai)
    {
        var query = _context.KetQuaThis.AsNoTracking().Include(k => k.SinhVien).Include(k => k.KyThi).AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var search = keyword.Trim();
            query = query.Where(k => k.SinhVien!.MaSV.Contains(search) || k.SinhVien.HoTen.Contains(search));
        }
        if (kyThiId.HasValue) query = query.Where(k => k.KyThiId == kyThiId.Value);
        if (!string.IsNullOrWhiteSpace(trangThai)) query = query.Where(k => k.TrangThaiDat == trangThai);

        var items = await query.OrderBy(k => k.SinhVien!.MaSV).ToListAsync();
        var sb = new StringBuilder();
        sb.AppendLine("MaSV,HoTen,MaKyThi,TenKyThi,DiemLyThuyet,DiemThucHanh,DiemTongKet,TrangThaiDat,SoChungChi,GhiChu");
        foreach (var k in items)
            sb.AppendLine($"{Escape(k.SinhVien!.MaSV)},{Escape(k.SinhVien.HoTen)},{Escape(k.KyThi!.MaKyThi)},{Escape(k.KyThi.TenKyThi)},{k.DiemLyThuyet},{k.DiemThucHanh},{k.DiemTongKet},{Escape(k.TrangThaiDat)},{Escape(k.SoChungChi)},{Escape(k.GhiChu)}");

        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv; charset=utf-8", "KetQuaThi.csv");
    }

    private static string Escape(string? value)
    {
        var text = value ?? string.Empty;
        return text.Contains(',') || text.Contains('"') || text.Contains('\n')
            ? "\"" + text.Replace("\"", "\"\"") + "\""
            : text;
    }
}
