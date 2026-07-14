using System.Diagnostics;
using ChazhiduWMS.Models;
using ChazhiduWMS.Models.ViewModels;
using ChazhiduWMS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace ChazhiduWMS.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _db;

        public HomeController(ILogger<HomeController> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var materialStats = await _db.NguyenLieus
                .AsNoTracking()
                .Where(x => !x.DaXoa)
                .GroupBy(x => 1)
                .Select(group => new
                {
                    Total = group.Count(),
                    LowStock = group.Count(x => x.SoLuongTon <= x.NguongToiThieu)
                })
                .SingleOrDefaultAsync();

            var model = new DashboardViewModel
            {
                TongNguyenLieu = materialStats?.Total ?? 0,
                NguyenLieuSapHet = materialStats?.LowStock ?? 0
            };

            model.DanhSachSapHet = await _db.NguyenLieus
                .AsNoTracking()
                .Where(x => !x.DaXoa && x.SoLuongTon <= x.NguongToiThieu)
                .OrderBy(x => x.SoLuongTon)
                .Take(5)
                .ToListAsync();

            model.TongPhieuNhap = await _db.PhieuNhaps.CountAsync(x => x.TrangThai == "ChoXacNhan");
            model.TongPhieuXuat = await _db.PhieuXuats.CountAsync(x => x.TrangThai == "ChoXacNhan");

            model.TongGiaTriNhap = await _db.PhieuNhaps
                .Where(x => x.TrangThai != "DaHuy")
                .SumAsync(x => (decimal?)x.TongTien) ?? 0m;

            model.TongGiaTriXuat = await _db.PhieuXuats
                .Where(x => x.TrangThai != "DaHuy" && x.TrangThai != "GiaoHangThatBai")
                .SumAsync(x => (decimal?)x.TongTien) ?? 0m;

            model.PhieuNhapGanDay = await _db.PhieuNhaps
                .AsNoTracking()
                .Include(x => x.NhaCungCap)
                .OrderByDescending(x => x.NgayTao)
                .Take(5)
                .ToListAsync();

            model.PhieuXuatGanDay = await _db.PhieuXuats
                .AsNoTracking()
                .OrderByDescending(x => x.NgayTao)
                .Take(5)
                .ToListAsync();

            return View(model);
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
