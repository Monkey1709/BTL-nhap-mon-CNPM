using Microsoft.AspNetCore.Mvc;
using ChazhiduWMS.Models;
using ChazhiduWMS.Data;

namespace ChazhiduWMS.Controllers
{
    public class ImportOrdersController : Controller
    {
        public IActionResult Index(string search)
        {
            var data = FakeDataStore.ImportOrders.AsEnumerable();

            if (!string.IsNullOrEmpty(search))
            {
                data = data.Where(x =>
                    x.MaPhieu.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.TenNhaCungCap != null && x.TenNhaCungCap.Contains(search, StringComparison.OrdinalIgnoreCase)));
            }

            return View(data.OrderByDescending(x => x.NgayNhap).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadDropdowns();

            var model = new ImportOrder();
            model.Details.Add(new ImportOrderDetail());
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(ImportOrder model)
        {
            // Loại bỏ các dòng chi tiết trống (chưa chọn nguyên liệu hoặc số lượng = 0)
            model.Details = model.Details?
                .Where(d => d.NguyenLieuID > 0 && d.SoLuong > 0)
                .ToList() ?? new List<ImportOrderDetail>();

            if (model.Details.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Vui lòng thêm ít nhất một nguyên liệu vào phiếu nhập");
            }

            // Kiểm tra trùng nguyên liệu trong cùng phiếu
            var trung = model.Details.GroupBy(d => d.NguyenLieuID).Any(g => g.Count() > 1);
            if (trung)
            {
                ModelState.AddModelError(string.Empty, "Một nguyên liệu chỉ được xuất hiện một lần trong phiếu nhập");
            }

            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                if (model.Details.Count == 0) model.Details.Add(new ImportOrderDetail());
                return View(model);
            }

            // Gắn tên nguyên liệu / đơn vị tính cho từng dòng chi tiết
            foreach (var d in model.Details)
            {
                var mat = FakeDataStore.Materials.FirstOrDefault(m => m.Id == d.NguyenLieuID);
                if (mat != null)
                {
                    d.TenNguyenLieu = mat.TenNguyenLieu;
                    d.DonViTinh = mat.DonViTinh;
                }
            }

            var supplier = FakeDataStore.Suppliers.FirstOrDefault(s => s.Id == model.NhaCungCapID);

            model.Id = FakeDataStore.GetNextImportOrderId();
            model.MaPhieu = $"PN{DateTime.Now:yyyyMMdd}{model.Id:D3}";
            model.TenNhaCungCap = supplier?.TenNhaCungCap;
            model.NgayNhap = DateTime.Now;
            model.TrangThai = "ChoXacNhan";
            model.TongTien = model.Details.Sum(d => d.ThanhTien);
            model.NguoiTao = User?.Identity?.Name ?? "admin";

            FakeDataStore.ImportOrders.Add(model);

            TempData["Success"] = $"Đã tạo phiếu nhập {model.MaPhieu} thành công";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var item = FakeDataStore.ImportOrders.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public IActionResult XacNhan(int id)
        {
            var item = FakeDataStore.ImportOrders.FirstOrDefault(x => x.Id == id);
            if (item != null && item.TrangThai == "ChoXacNhan")
            {
                item.TrangThai = "DaXacNhan";
                item.NgayXacNhan = DateTime.Now;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult NhapKho(int id)
        {
            var item = FakeDataStore.ImportOrders.FirstOrDefault(x => x.Id == id);
            if (item != null && item.TrangThai == "DaXacNhan")
            {
                // Cộng số lượng nhập vào tồn kho của từng nguyên liệu
                foreach (var d in item.Details)
                {
                    var mat = FakeDataStore.Materials.FirstOrDefault(m => m.Id == d.NguyenLieuID);
                    if (mat != null) mat.SoLuongTon += d.SoLuong;
                }
                item.TrangThai = "DaNhapKho";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Huy(int id)
        {
            var item = FakeDataStore.ImportOrders.FirstOrDefault(x => x.Id == id);
            if (item != null && item.TrangThai != "DaNhapKho")
            {
                item.TrangThai = "DaHuy";
            }
            return RedirectToAction(nameof(Index));
        }

        private void LoadDropdowns()
        {
            ViewBag.Suppliers = FakeDataStore.Suppliers.Where(s => s.TrangThai == "HoatDong").ToList();
            ViewBag.Materials = FakeDataStore.Materials.ToList();
        }
    }
}