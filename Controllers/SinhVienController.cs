using BaiKiemTra.Data;
using BaiKiemTra.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaiKiemTra.Controllers;

public class SinhVienController : Controller
{
    private readonly ApplicationDbContext _context;

    public SinhVienController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchString)
    {
        var query = _context.SinhViens.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var keyword = searchString.Trim();
            query = query.Where(s => s.MaSV.Contains(keyword) || s.HoTen.Contains(keyword) || s.Lop.Contains(keyword));
        }

        ViewData["SearchString"] = searchString;
        return View(await query.OrderBy(s => s.MaSV).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.SinhViens.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SinhVien sinhVien)
    {
        if (await _context.SinhViens.AnyAsync(s => s.MaSV == sinhVien.MaSV))
            ModelState.AddModelError("MaSV", "Mã sinh viên đã tồn tại.");

        if (!ModelState.IsValid) return View(sinhVien);

        _context.Add(sinhVien);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Thêm sinh viên thành công.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.SinhViens.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SinhVien sinhVien)
    {
        if (id != sinhVien.Id) return NotFound();
        if (await _context.SinhViens.AnyAsync(s => s.MaSV == sinhVien.MaSV && s.Id != id))
            ModelState.AddModelError("MaSV", "Mã sinh viên đã tồn tại.");

        if (!ModelState.IsValid) return View(sinhVien);

        _context.Update(sinhVien);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Cập nhật sinh viên thành công.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.SinhViens.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.SinhViens.FindAsync(id);
        if (item != null)
        {
            _context.SinhViens.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Xóa sinh viên thành công.";
        }
        return RedirectToAction(nameof(Index));
    }
}
