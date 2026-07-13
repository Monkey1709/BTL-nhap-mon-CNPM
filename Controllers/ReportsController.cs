using Microsoft.AspNetCore.Mvc;
using ChazhiduWMS.Data;

namespace ChazhiduWMS.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.TotalMaterials = FakeDataStore.Materials.Count;
            ViewBag.LowStockCount = FakeDataStore.Materials.Count(m => m.SoLuongTon <= m.NguongToiThieu);
            ViewBag.TotalImportValue = FakeDataStore.ImportOrders.Where(x => x.TrangThai == "DaNhapKho").Sum(x => x.TongTien);
            ViewBag.TotalExportValue = FakeDataStore.ExportOrders.Where(x => x.TrangThai == "HoanTat").Sum(x => x.TongTien);

            ViewBag.LowStockMaterials = FakeDataStore.Materials
                .Where(m => m.SoLuongTon <= m.NguongToiThieu)
                .OrderBy(m => m.SoLuongTon)
                .ToList();

            ViewBag.RecentImports = FakeDataStore.ImportOrders.OrderByDescending(x => x.NgayNhap).Take(5).ToList();
            ViewBag.RecentExports = FakeDataStore.ExportOrders.OrderByDescending(x => x.NgayXuat).Take(5).ToList();

            return View();
        }
    }
}