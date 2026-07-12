using Microsoft.AspNetCore.Mvc;
using ChazhiduWMS.Models;

namespace ChazhiduWMS.Controllers
{
    public class SuppliersController : Controller
    {
        private static List<Supplier> _fakeData = new List<Supplier>
        {
            new Supplier { Id = 1, TenNhaCungCap = "Công ty Trà hoa Sông Hồng", NguoiLienHe = "Lê Văn A", SoDienThoai = "0911111111", Email = "contact@songhongtea.vn", DiaChi = "Hà Nội", TrangThai = "HoatDong", NgayTao = DateTime.Now.AddMonths(-6) },
            new Supplier { Id = 2, TenNhaCungCap = "HTX Dược liệu Tam Đảo", NguoiLienHe = "Phạm Thị B", SoDienThoai = "0911111112", Email = "sales@tamdaoherb.vn", DiaChi = "Vĩnh Phúc", TrangThai = "HoatDong", NgayTao = DateTime.Now.AddMonths(-5) },
            new Supplier { Id = 3, TenNhaCungCap = "Công ty Bao bì Xanh", NguoiLienHe = "Hoàng Văn C", SoDienThoai = "0911111113", Email = "info@baobixanh.vn", DiaChi = "Hà Nội", TrangThai = "HoatDong", NgayTao = DateTime.Now.AddMonths(-4) },
            new Supplier { Id = 4, TenNhaCungCap = "Công ty Siro Việt", NguoiLienHe = "Ngô Thị D", SoDienThoai = "0911111114", Email = "contact@siroviet.vn", DiaChi = "Bắc Ninh", TrangThai = "HoatDong", NgayTao = DateTime.Now.AddMonths(-3) },
            new Supplier { Id = 5, TenNhaCungCap = "Nhà cung cấp ngừng hợp tác", NguoiLienHe = "Vũ Văn E", SoDienThoai = "0911111115", Email = "old@supplier.vn", DiaChi = "Hải Phòng", TrangThai = "NgungHopTac", NgayTao = DateTime.Now.AddMonths(-12) },
        };

        public IActionResult Index(string search)
        {
            var data = _fakeData.AsEnumerable();

            if (!string.IsNullOrEmpty(search))
            {
                data = data.Where(x =>
                    x.TenNhaCungCap.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.NguoiLienHe != null && x.NguoiLienHe.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                    (x.SoDienThoai != null && x.SoDienThoai.Contains(search, StringComparison.OrdinalIgnoreCase)));
            }

            return View(data.OrderByDescending(x => x.NgayTao).ToList());
        }

        [HttpGet]
        public IActionResult Create() => View(new Supplier());

        [HttpPost]
        public IActionResult Create(Supplier model)
        {
            if (!ModelState.IsValid) return View(model);

            model.Id = _fakeData.Any() ? _fakeData.Max(x => x.Id) + 1 : 1;
            model.NgayTao = DateTime.Now;
            _fakeData.Add(model);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _fakeData.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(Supplier model)
        {
            if (!ModelState.IsValid) return View(model);

            var item = _fakeData.FirstOrDefault(x => x.Id == model.Id);
            if (item != null)
            {
                item.TenNhaCungCap = model.TenNhaCungCap;
                item.NguoiLienHe = model.NguoiLienHe;
                item.SoDienThoai = model.SoDienThoai;
                item.Email = model.Email;
                item.DiaChi = model.DiaChi;
                item.TrangThai = model.TrangThai;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var item = _fakeData.FirstOrDefault(x => x.Id == id);
            if (item != null) _fakeData.Remove(item);

            return RedirectToAction(nameof(Index));
        }
    }
}