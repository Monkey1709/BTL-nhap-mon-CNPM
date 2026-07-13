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

        public async Task<IActionResult> Index(string search)
        {
            var query = _db.NhaCungCaps.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.TenNhaCungCap.Contains(search) ||
                    (x.NguoiLienHe != null && x.NguoiLienHe.Contains(search)) ||
                    (x.SoDienThoai != null && x.SoDienThoai.Contains(search)));
            }

            var entities = await query.OrderByDescending(x => x.NgayTao).ToListAsync();

            // Map entity sang ViewModel Supplier
            var suppliers = entities.Select(e => new Supplier
            {
                Id = e.NhaCungCapID,
                TenNhaCungCap = e.TenNhaCungCap,
                NguoiLienHe = e.NguoiLienHe,
                SoDienThoai = e.SoDienThoai,
                Email = e.Email,
                DiaChi = e.DiaChi,
                TrangThai = e.TrangThai,
                NgayTao = e.NgayTao
            }).ToList();

            return View(suppliers);
        }

        [HttpGet]
        public IActionResult Create() => View(new Supplier());

        [HttpPost]
        public async Task<IActionResult> Create(Supplier model)
        {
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
            var entity = await _db.NhaCungCaps.FindAsync(id);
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
                // Soft delete — đổi trạng thái thay vì xóa
                entity.TrangThai = "NgungHopTac";
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}