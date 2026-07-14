using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ChazhiduWMS.Data;
using ChazhiduWMS.Models;
using ChazhiduWMS.Models.Entities;

namespace ChazhiduWMS.Controllers
{
    [Authorize]
    public class SuppliersController : Controller
    {
        private readonly AppDbContext _db;

        public SuppliersController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var query = _db.NhaCungCaps.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x =>
                    x.TenNhaCungCap.Contains(search) ||
                    (x.NguoiLienHe != null && x.NguoiLienHe.Contains(search)) ||
                    (x.SoDienThoai != null && x.SoDienThoai.Contains(search)));
            }

            var suppliers = await query
                .OrderByDescending(x => x.NgayTao)
                .Select(e => new Supplier
                {
                    Id = e.NhaCungCapID,
                    TenNhaCungCap = e.TenNhaCungCap,
                    NguoiLienHe = e.NguoiLienHe,
                    SoDienThoai = e.SoDienThoai,
                    Email = e.Email,
                    DiaChi = e.DiaChi,
                    TrangThai = e.TrangThai,
                    NgayTao = e.NgayTao
                })
                .ToListAsync();

            return View(suppliers);
        }

        [HttpGet]
        public IActionResult Create() => View(new Supplier());

        [HttpPost]
        public async Task<IActionResult> Create(Supplier model)
        {
            Normalize(model);
            ValidateStatus(model);
            if (!ModelState.IsValid) return View(model);

            var entity = new NhaCungCapEntity
            {
                TenNhaCungCap = model.TenNhaCungCap,
                NguoiLienHe = model.NguoiLienHe,
                SoDienThoai = model.SoDienThoai,
                Email = model.Email,
                DiaChi = model.DiaChi,
                TrangThai = model.TrangThai
            };

            _db.NhaCungCaps.Add(entity);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _db.NhaCungCaps.AsNoTracking()
                .SingleOrDefaultAsync(x => x.NhaCungCapID == id);
            if (entity == null) return NotFound();

            var model = new Supplier
            {
                Id = entity.NhaCungCapID,
                TenNhaCungCap = entity.TenNhaCungCap,
                NguoiLienHe = entity.NguoiLienHe,
                SoDienThoai = entity.SoDienThoai,
                Email = entity.Email,
                DiaChi = entity.DiaChi,
                TrangThai = entity.TrangThai,
                NgayTao = entity.NgayTao
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Supplier model)
        {
            Normalize(model);
            ValidateStatus(model);
            if (!ModelState.IsValid) return View(model);

            var entity = await _db.NhaCungCaps.FindAsync(model.Id);
            if (entity == null) return NotFound();

            entity.TenNhaCungCap = model.TenNhaCungCap;
            entity.NguoiLienHe = model.NguoiLienHe;
            entity.SoDienThoai = model.SoDienThoai;
            entity.Email = model.Email;
            entity.DiaChi = model.DiaChi;
            entity.TrangThai = model.TrangThai;

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.NhaCungCaps.FindAsync(id);
            if (entity != null)
            {
                entity.TrangThai = "NgungHopTac";
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private void ValidateStatus(Supplier model)
        {
            if (model.TrangThai is not ("HoatDong" or "NgungHopTac"))
            {
                ModelState.AddModelError(nameof(model.TrangThai), "Trạng thái không hợp lệ");
            }
        }

        private static void Normalize(Supplier model)
        {
            model.TenNhaCungCap = model.TenNhaCungCap?.Trim() ?? string.Empty;
            model.NguoiLienHe = string.IsNullOrWhiteSpace(model.NguoiLienHe) ? null : model.NguoiLienHe.Trim();
            model.SoDienThoai = string.IsNullOrWhiteSpace(model.SoDienThoai) ? null : model.SoDienThoai.Trim();
            model.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
            model.DiaChi = string.IsNullOrWhiteSpace(model.DiaChi) ? null : model.DiaChi.Trim();
        }
    }
}
