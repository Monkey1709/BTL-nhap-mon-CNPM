using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ChazhiduWMS.Data;
using ChazhiduWMS.Models;

namespace ChazhiduWMS.Controllers
{
    [Authorize]
    public class IngredientsController : Controller
    {
        private readonly AppDbContext _db;

        public IngredientsController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string search)
        {
            var query = _db.NguyenLieus
                .Include(x => x.DanhMuc)
                .Include(x => x.NhaCungCap)
                .Where(x => !x.DaXoa);

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.TenNguyenLieu.Contains(search) ||
                    x.MaNguyenLieu.Contains(search));
            }

            var entities = await query.OrderByDescending(x => x.NgayTao).ToListAsync();

            // Map entity sang ViewModel Ingredient
            var ingredients = entities.Select(e => new Ingredient
            {
                Id = e.NguyenLieuID,
                Name = e.TenNguyenLieu,
                Category = e.DanhMuc?.TenDanhMuc ?? "",
                Unit = e.DonViTinh,
                Price = e.GiaNhap,
                Quantity = (int)e.SoLuongTon,
                MinThreshold = (int)e.NguongToiThieu,
                ExpiryDate = e.HanSuDung,
                SupplierId = e.NhaCungCapID
            }).ToList();

            return View(ingredients);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View(new Ingredient());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Ingredient model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            // Tạo mã nguyên liệu tự động
            var lastCode = await _db.NguyenLieus
                .OrderByDescending(x => x.NguyenLieuID)
                .Select(x => x.MaNguyenLieu)
                .FirstOrDefaultAsync();

            int nextNum = 1;
            if (!string.IsNullOrEmpty(lastCode) && lastCode.StartsWith("NL"))
            {
                int.TryParse(lastCode[2..], out nextNum);
                nextNum++;
            }

            // Lấy DanhMucID từ tên danh mục
            var danhMuc = await _db.DanhMucs.FirstOrDefaultAsync(d => d.TenDanhMuc == model.Category);
            int danhMucId = danhMuc?.DanhMucID ?? 1;

            var entity = new Models.Entities.NguyenLieu
            {
                MaNguyenLieu = $"NL{nextNum:D4}",
                TenNguyenLieu = model.Name,
                DanhMucID = danhMucId,
                NhaCungCapID = model.SupplierId,
                DonViTinh = model.Unit,
                GiaNhap = model.Price,
                SoLuongTon = model.Quantity,
                NguongToiThieu = model.MinThreshold,
                HanSuDung = model.ExpiryDate
            };

            _db.NguyenLieus.Add(entity);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _db.NguyenLieus
                .Include(x => x.DanhMuc)
                .FirstOrDefaultAsync(x => x.NguyenLieuID == id);

            if (entity == null) return NotFound();

            var model = new Ingredient
            {
                Id = entity.NguyenLieuID,
                Name = entity.TenNguyenLieu,
                Category = entity.DanhMuc?.TenDanhMuc ?? "",
                Unit = entity.DonViTinh,
                Price = entity.GiaNhap,
                Quantity = (int)entity.SoLuongTon,
                MinThreshold = (int)entity.NguongToiThieu,
                ExpiryDate = entity.HanSuDung,
                SupplierId = entity.NhaCungCapID
            };

            await LoadDropdowns();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Ingredient model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            var entity = await _db.NguyenLieus.FindAsync(model.Id);
            if (entity == null) return NotFound();

            var danhMuc = await _db.DanhMucs.FirstOrDefaultAsync(d => d.TenDanhMuc == model.Category);

            entity.TenNguyenLieu = model.Name;
            entity.DanhMucID = danhMuc?.DanhMucID ?? entity.DanhMucID;
            entity.NhaCungCapID = model.SupplierId;
            entity.DonViTinh = model.Unit;
            entity.GiaNhap = model.Price;
            entity.NguongToiThieu = model.MinThreshold;
            entity.HanSuDung = model.ExpiryDate;

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.NguyenLieus.FindAsync(id);
            if (entity != null)
            {
                // Soft delete — đánh dấu DaXoa = true
                entity.DaXoa = true;
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdowns()
        {
            ViewBag.Categories = await _db.DanhMucs
                .Where(d => d.DangSuDung)
                .OrderBy(d => d.TenDanhMuc)
                .ToListAsync();

            ViewBag.Suppliers = await _db.NhaCungCaps
                .Where(s => s.TrangThai == "HoatDong")
                .OrderBy(s => s.TenNhaCungCap)
                .ToListAsync();
        }
    }
}