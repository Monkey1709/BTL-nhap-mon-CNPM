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
            ViewBag.TotalMaterials = await _db.NguyenLieus.CountAsync(nl => !nl.DaXoa);
            ViewBag.LowStockCount = await _db.NguyenLieus.CountAsync(nl => !nl.DaXoa && nl.SoLuongTon <= nl.NguongToiThieu);
            ViewBag.TotalImportValue = await _db.PhieuNhaps.Where(x => x.TrangThai == "DaNhapKho").SumAsync(x => x.TongTien);
            ViewBag.TotalExportValue = await _db.PhieuXuats.Where(x => x.TrangThai == "HoanTat").SumAsync(x => x.TongTien);

            ViewBag.LowStockMaterials = await _db.NguyenLieus
                .Include(nl => nl.DanhMuc).Include(nl => nl.NhaCungCap)
                .Where(nl => !nl.DaXoa && nl.SoLuongTon <= nl.NguongToiThieu)
                .OrderBy(nl => nl.SoLuongTon).ToListAsync();

            var deadline = DateTime.Today.AddDays(7);
            ViewBag.ExpiringMaterials = await _db.NguyenLieus
                .Where(nl => !nl.DaXoa && nl.HanSuDung != null && nl.HanSuDung <= deadline)
                .OrderBy(nl => nl.HanSuDung).ToListAsync();

            ViewBag.RecentImports = await _db.PhieuNhaps.Include(x => x.NhaCungCap).Include(x => x.NguoiTao)
                .OrderByDescending(x => x.NgayNhap).Take(5).ToListAsync();

            ViewBag.RecentExports = await _db.PhieuXuats.Include(x => x.NguoiTao)
                .OrderByDescending(x => x.NgayXuat).Take(5).ToListAsync();

            ViewBag.RecentLogs = await _db.NhatKyTonKhos.Include(x => x.NguyenLieu).Include(x => x.NguoiThucHien)
                .OrderByDescending(x => x.ThoiDiem).Take(10).ToListAsync();

            return View();
        }
    }
}