using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ChazhiduWMS.Data;

namespace ChazhiduWMS.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly AppDbContext _db;

        public ReportsController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var materialStats = await _db.NguyenLieus
                .AsNoTracking()
                .Where(nl => !nl.DaXoa)
                .GroupBy(nl => 1)
                .Select(group => new
                {
                    Total = group.Count(),
                    LowStock = group.Count(nl => nl.SoLuongTon <= nl.NguongToiThieu)
                })
                .SingleOrDefaultAsync();

            ViewBag.TotalMaterials = materialStats?.Total ?? 0;
            ViewBag.LowStockCount = materialStats?.LowStock ?? 0;
            ViewBag.TotalImportValue = await _db.PhieuNhaps.Where(x => x.TrangThai == "DaNhapKho").SumAsync(x => x.TongTien);
            ViewBag.TotalExportValue = await _db.PhieuXuats.Where(x => x.TrangThai == "HoanTat").SumAsync(x => x.TongTien);

            ViewBag.LowStockMaterials = await _db.NguyenLieus
                .AsNoTracking()
                .Include(nl => nl.DanhMuc).Include(nl => nl.NhaCungCap)
                .Where(nl => !nl.DaXoa && nl.SoLuongTon <= nl.NguongToiThieu)
                .OrderBy(nl => nl.SoLuongTon).ToListAsync();

            var deadline = DateTime.Today.AddDays(7);
            ViewBag.ExpiringMaterials = await _db.NguyenLieus
                .AsNoTracking()
                .Where(nl => !nl.DaXoa && nl.HanSuDung != null && nl.HanSuDung >= DateTime.Today && nl.HanSuDung <= deadline)
                .OrderBy(nl => nl.HanSuDung).ToListAsync();

            ViewBag.RecentImports = await _db.PhieuNhaps.AsNoTracking().Include(x => x.NhaCungCap).Include(x => x.NguoiTao)
                .OrderByDescending(x => x.NgayNhap).Take(5).ToListAsync();

            ViewBag.RecentExports = await _db.PhieuXuats.AsNoTracking().Include(x => x.NguoiTao)
                .OrderByDescending(x => x.NgayXuat).Take(5).ToListAsync();

            ViewBag.RecentLogs = await _db.NhatKyTonKhos.AsNoTracking().Include(x => x.NguyenLieu).Include(x => x.NguoiThucHien)
                .OrderByDescending(x => x.ThoiDiem).Take(10).ToListAsync();

            return View();
        }
    }
}
