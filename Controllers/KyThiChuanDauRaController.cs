using BaiKiemTra.Data;
using BaiKiemTra.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaiKiemTra.Controllers;

public class KyThiChuanDauRaController : Controller
{
    private readonly ApplicationDbContext _context;
    public KyThiChuanDauRaController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.KyThiChuanDauRas.AsNoTracking().OrderBy(k => k.NgayThi).ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.KyThiChuanDauRas.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KyThiChuanDauRa item)
    {
        if (await _context.KyThiChuanDauRas.AnyAsync(k => k.MaKyThi == item.MaKyThi))
            ModelState.AddModelError("MaKyThi", "Mã kỳ thi đã tồn tại.");
        if (!ModelState.IsValid) return View(item);
        _context.Add(item); await _context.SaveChangesAsync();
        TempData["Success"] = "Thêm kỳ thi thành công.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.KyThiChuanDauRas.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, KyThiChuanDauRa item)
    {
        if (id != item.Id) return NotFound();
        if (await _context.KyThiChuanDauRas.AnyAsync(k => k.MaKyThi == item.MaKyThi && k.Id != id))
            ModelState.AddModelError("MaKyThi", "Mã kỳ thi đã tồn tại.");
        if (!ModelState.IsValid) return View(item);
        _context.Update(item); await _context.SaveChangesAsync();
        TempData["Success"] = "Cập nhật kỳ thi thành công.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.KyThiChuanDauRas.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.KyThiChuanDauRas.FindAsync(id);
        if (item != null) { _context.Remove(item); await _context.SaveChangesAsync(); TempData["Success"] = "Xóa kỳ thi thành công."; }
        return RedirectToAction(nameof(Index));
    }
}
