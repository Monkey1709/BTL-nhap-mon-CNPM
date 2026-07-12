using Microsoft.AspNetCore.Mvc;
using ChazhiduWMS.Models;
using ChazhiduWMS.Data;

namespace ChazhiduWMS.Controllers
{
    public class SuppliersController : Controller
    {
        private static List<Supplier> _fakeData => FakeDataStore.Suppliers;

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