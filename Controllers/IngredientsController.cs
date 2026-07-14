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

        public async Task<IActionResult> Index(string? search)
        {
            var query = _db.NguyenLieus
                .AsNoTracking()
                .Where(x => !x.DaXoa);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x =>
                    x.TenNguyenLieu.Contains(search) ||
                    x.MaNguyenLieu.Contains(search));
            }

            var ingredients = await query
                .OrderByDescending(x => x.NgayTao)
                .Select(e => new Ingredient
                {
                    Id = e.NguyenLieuID,
                    Name = e.TenNguyenLieu,
                    Category = e.DanhMuc != null ? e.DanhMuc.TenDanhMuc : string.Empty,
                    Unit = e.DonViTinh,
                    Price = e.GiaNhap,
                    Quantity = e.SoLuongTon,
                    MinThreshold = e.NguongToiThieu,
                    ExpiryDate = e.HanSuDung,
                    SupplierId = e.NhaCungCapID
                })
                .ToListAsync();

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
            Normalize(model);
            var danhMuc = await ValidateReferences(model);

            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            var lastCode = await _db.NguyenLieus
                .AsNoTracking()
                .OrderByDescending(x => x.NguyenLieuID)
                .Select(x => x.MaNguyenLieu)
                .FirstOrDefaultAsync();

            int nextNum = 1;
            if (!string.IsNullOrEmpty(lastCode) && lastCode.StartsWith("NL"))
            {
                int.TryParse(lastCode[2..], out nextNum);
                nextNum++;
            }

            var entity = new Models.Entities.NguyenLieu
            {
                MaNguyenLieu = $"NL{nextNum:D4}",
                TenNguyenLieu = model.Name,
                DanhMucID = danhMuc!.DanhMucID,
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
                .AsNoTracking()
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
                Quantity = entity.SoLuongTon,
                MinThreshold = entity.NguongToiThieu,
                ExpiryDate = entity.HanSuDung,
                SupplierId = entity.NhaCungCapID
            };

            await LoadDropdowns();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Ingredient model)
        {
            Normalize(model);
            var danhMuc = await ValidateReferences(model);

            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            var entity = await _db.NguyenLieus.FindAsync(model.Id);
            if (entity == null) return NotFound();

            entity.TenNguyenLieu = model.Name;
            entity.DanhMucID = danhMuc!.DanhMucID;
            entity.NhaCungCapID = model.SupplierId;
            entity.DonViTinh = model.Unit;
            entity.GiaNhap = model.Price;
            entity.NguongToiThieu = model.MinThreshold;
            entity.HanSuDung = model.ExpiryDate;
            entity.NgayCapNhat = DateTime.Now;

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.NguyenLieus.FindAsync(id);
            if (entity != null)
            {
                entity.DaXoa = true;
                entity.DangSuDung = false;
                entity.NgayCapNhat = DateTime.Now;
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdowns()
        {
            ViewBag.Categories = await _db.DanhMucs
                .AsNoTracking()
                .Where(d => d.DangSuDung)
                .OrderBy(d => d.TenDanhMuc)
                .ToListAsync();

            ViewBag.Suppliers = await _db.NhaCungCaps
                .AsNoTracking()
                .Where(s => s.TrangThai == "HoatDong")
                .OrderBy(s => s.TenNhaCungCap)
                .ToListAsync();
        }

        private async Task<Models.Entities.DanhMuc?> ValidateReferences(Ingredient model)
        {
            var category = await _db.DanhMucs.AsNoTracking().SingleOrDefaultAsync(d =>
                d.TenDanhMuc == model.Category && d.DangSuDung);

            if (category == null)
            {
                ModelState.AddModelError(nameof(model.Category), "Danh mục không tồn tại hoặc đã ngừng sử dụng");
            }

            if (model.SupplierId.HasValue && !await _db.NhaCungCaps.AsNoTracking().AnyAsync(s =>
                    s.NhaCungCapID == model.SupplierId.Value && s.TrangThai == "HoatDong"))
            {
                ModelState.AddModelError(nameof(model.SupplierId), "Nhà cung cấp không tồn tại hoặc đã ngừng hợp tác");
            }

            return category;
        }

        private static void Normalize(Ingredient model)
        {
            model.Name = model.Name?.Trim() ?? string.Empty;
            model.Category = model.Category?.Trim() ?? string.Empty;
            model.Unit = model.Unit?.Trim() ?? string.Empty;
        }
    }
}
