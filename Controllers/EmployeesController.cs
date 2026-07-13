using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ChazhiduWMS.Data;
using ChazhiduWMS.Models;
using ChazhiduWMS.Models.Entities;
using System.Security.Cryptography;
using System.Text;

namespace ChazhiduWMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeesController : Controller
    {
        private readonly AppDbContext _db;

        public EmployeesController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string search)
        {
            var query = _db.NguoiDungs.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.HoTen.Contains(search) ||
                    x.TenDangNhap.Contains(search));
            }

            var data = await query.OrderByDescending(x => x.NgayTao).ToListAsync();

            // Map entity sang ViewModel Employee
            var employees = data.Select(u => new Employee
            {
                Id = u.NguoiDungID,
                Username = u.TenDangNhap,
                FullName = u.HoTen,
                Email = u.Email,
                PhoneNumber = u.SoDienThoai,
                Role = u.VaiTro,
                IsActive = u.DangHoatDong
            }).ToList();

            return View(employees);
        }

        [HttpGet]
        public IActionResult Create() => View(new Employee());

        [HttpPost]
        public async Task<IActionResult> Create(Employee model)
        {
            if (!ModelState.IsValid) return View(model);

            // Kiểm tra tên đăng nhập đã tồn tại
            if (await _db.NguoiDungs.AnyAsync(u => u.TenDangNhap == model.Username))
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại");
                return View(model);
            }

            var entity = new NguoiDung
            {
                TenDangNhap = model.Username,
                MatKhauMaHoa = HashPasswordSha256(model.Password ?? "Password123!"),
                HoTen = model.FullName,
                Email = model.Email,
                SoDienThoai = model.PhoneNumber,
                VaiTro = model.Role,
                DangHoatDong = model.IsActive
            };

            _db.NguoiDungs.Add(entity);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _db.NguoiDungs.FindAsync(id);
            if (entity == null) return NotFound();

            var model = new Employee
            {
                Id = entity.NguoiDungID,
                Username = entity.TenDangNhap,
                FullName = entity.HoTen,
                Email = entity.Email,
                PhoneNumber = entity.SoDienThoai,
                Role = entity.VaiTro,
                IsActive = entity.DangHoatDong
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Employee model)
        {
            if (!ModelState.IsValid) return View(model);

            var entity = await _db.NguoiDungs.FindAsync(model.Id);
            if (entity == null) return NotFound();

            // Kiểm tra username trùng (trừ chính mình)
            if (await _db.NguoiDungs.AnyAsync(u => u.TenDangNhap == model.Username && u.NguoiDungID != model.Id))
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại");
                return View(model);
            }

            entity.TenDangNhap = model.Username;
            entity.HoTen = model.FullName;
            entity.Email = model.Email;
            entity.SoDienThoai = model.PhoneNumber;
            entity.VaiTro = model.Role;
            entity.DangHoatDong = model.IsActive;

            if (!string.IsNullOrEmpty(model.Password))
            {
                entity.MatKhauMaHoa = HashPasswordSha256(model.Password);
            }

            entity.NgayCapNhat = DateTime.Now;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.NguoiDungs.FindAsync(id);
            if (entity != null)
            {
                // Soft delete — vô hiệu hóa thay vì xóa
                entity.DangHoatDong = false;
                entity.NgayCapNhat = DateTime.Now;
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private static byte[] HashPasswordSha256(string password)
        {
            byte[] passwordBytes = Encoding.Unicode.GetBytes(password);
            return SHA256.HashData(passwordBytes);
        }
    }
}