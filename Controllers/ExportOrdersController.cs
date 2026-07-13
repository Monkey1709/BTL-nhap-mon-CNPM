using Microsoft.AspNetCore.Mvc;
using ChazhiduWMS.Models;
using ChazhiduWMS.Data;

namespace ChazhiduWMS.Controllers
{
    public class ExportOrdersController : Controller
    {
        public IActionResult Index(string search)
        {
            var data = FakeDataStore.ExportOrders.AsEnumerable();

            if (!string.IsNullOrEmpty(search))
            {
                data = data.Where(x =>
                    x.MaPhieu.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.MucDichXuat != null && x.MucDichXuat.Contains(search, StringComparison.OrdinalIgnoreCase)));
            }

            return View(data.OrderByDescending(x => x.NgayXuat).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadDropdowns();
            var model = new ExportOrder();
            model.Details.Add(new ExportOrderDetail());
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(ExportOrder model)
        {
            model.Details = model.Details?
                .Where(d => d.NguyenLieuID > 0 && d.SoLuong > 0)
                .ToList() ?? new List<ExportOrderDetail>();

            if (model.Details.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Vui lòng thêm ít nhất một nguyên liệu vào phiếu xuất");
            }

            var trung = model.Details.GroupBy(d => d.NguyenLieuID).Any(g => g.Count() > 1);
            if (trung)
            {
                ModelState.AddModelError(string.Empty, "Một nguyên liệu chỉ được xuất hiện một lần trong phiếu xuất");
            }

            // Kiểm tra tồn kho đủ hàng cho từng dòng
            foreach (var d in model.Details)
            {
                var mat = FakeDataStore.Materials.FirstOrDefault(m => m.Id == d.NguyenLieuID);
                if (mat != null && d.SoLuong > mat.SoLuongTon)
                {
                    ModelState.AddModelError(string.Empty,
                        $"'{mat.TenNguyenLieu}' không đủ tồn kho (còn {mat.SoLuongTon} {mat.DonViTinh}, yêu cầu {d.SoLuong})");
                }
            }

            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                if (model.Details.Count == 0) model.Details.Add(new ExportOrderDetail());
                return View(model);
            }

            foreach (var d in model.Details)
            {
                var mat = FakeDataStore.Materials.FirstOrDefault(m => m.Id == d.NguyenLieuID);
                if (mat != null)
                {
                    d.TenNguyenLieu = mat.TenNguyenLieu;
                    d.DonViTinh = mat.DonViTinh;
                }
            }

            model.Id = FakeDataStore.GetNextExportOrderId();
            model.MaPhieu = $"PX{DateTime.Now:yyyyMMdd}{model.Id:D3}";
            model.NgayXuat = DateTime.Now;
            model.TrangThai = "ChoXacNhan";
            model.TongTien = model.Details.Sum(d => d.ThanhTien);
            model.NguoiTao = User?.Identity?.Name ?? "admin";

            FakeDataStore.ExportOrders.Add(model);

            TempData["Success"] = $"Đã tạo phiếu xuất {model.MaPhieu} thành công";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var item = FakeDataStore.ExportOrders.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public IActionResult XacNhan(int id)
        {
            var item = FakeDataStore.ExportOrders.FirstOrDefault(x => x.Id == id);
            if (item != null && item.TrangThai == "ChoXacNhan")
            {
                // Trừ tồn kho ngay khi được duyệt (giữ chỗ hàng cho đơn xuất)
                foreach (var d in item.Details)
                {
                    var mat = FakeDataStore.Materials.FirstOrDefault(m => m.Id == d.NguyenLieuID);
                    if (mat != null) mat.SoLuongTon -= d.SoLuong;
                }
                item.TrangThai = "DaXacNhan";
                item.NgayXacNhan = DateTime.Now;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult GiaoHang(int id)
        {
            var item = FakeDataStore.ExportOrders.FirstOrDefault(x => x.Id == id);
            if (item != null && item.TrangThai == "DaXacNhan")
            {
                item.TrangThai = "DangGiaoHang";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult HoanTat(int id)
        {
            var item = FakeDataStore.ExportOrders.FirstOrDefault(x => x.Id == id);
            if (item != null && item.TrangThai == "DangGiaoHang")
            {
                item.TrangThai = "HoanTat";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult GiaoThatBai(int id)
        {
            var item = FakeDataStore.ExportOrders.FirstOrDefault(x => x.Id == id);
            if (item != null && item.TrangThai == "DangGiaoHang")
            {
                // Hoàn lại tồn kho vì giao hàng thất bại
                foreach (var d in item.Details)
                {
                    var mat = FakeDataStore.Materials.FirstOrDefault(m => m.Id == d.NguyenLieuID);
                    if (mat != null) mat.SoLuongTon += d.SoLuong;
                }
                item.TrangThai = "GiaoThatBai";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Huy(int id)
        {
            var item = FakeDataStore.ExportOrders.FirstOrDefault(x => x.Id == id);
            if (item != null && item.TrangThai == "ChoXacNhan")
            {
                item.TrangThai = "DaHuy";
            }
            return RedirectToAction(nameof(Index));
        }

        private void LoadDropdowns()
        {
            ViewBag.Materials = FakeDataStore.Materials.ToList();
        }
    }
}