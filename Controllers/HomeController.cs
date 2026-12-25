using System.Diagnostics;
using BaiKiemTra.Data;
using BaiKiemTra.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaiKiemTra.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var totalThiSinh = await _context.KetQuaThis.Select(k => k.SinhVienId).Distinct().CountAsync();
        var totalKetQua = await _context.KetQuaThis.CountAsync();
        var datCount = await _context.KetQuaThis.CountAsync(k => k.TrangThaiDat == "Đạt");
        var tiLeDat = totalKetQua == 0 ? 0 : Math.Round(datCount * 100.0 / totalKetQua, 1);
        var diemTrungBinh = totalKetQua == 0 ? 0 : await _context.KetQuaThis.AverageAsync(k => k.DiemTongKet);

        ViewBag.TotalThiSinh = totalThiSinh;
        ViewBag.TiLeDat = tiLeDat;
        ViewBag.DiemTrungBinh = Math.Round(diemTrungBinh, 2);
        ViewBag.SoKetQua = totalKetQua;
        ViewBag.TheoKyThi = await _context.KetQuaThis
            .Include(k => k.KyThi)
            .GroupBy(k => k.KyThi!.TenKyThi)
            .Select(g => new { TenKyThi = g.Key, Tong = g.Count(), Dat = g.Count(k => k.TrangThaiDat == "Đạt") })
            .ToListAsync();

        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
