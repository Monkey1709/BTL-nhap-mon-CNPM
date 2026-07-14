using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ChazhiduWMS.Data;
using ChazhiduWMS.Models;
using ChazhiduWMS.Models.Entities;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ChazhiduWMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeesController : Controller
    {
        private static readonly HashSet<string> ValidRoles = new(StringComparer.Ordinal)
        {
            "Admin", "QuanLyKho", "NhanVienKho", "KeToan"
        };

        private readonly AppDbContext _db;

        public EmployeesController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var query = _db.NguoiDungs.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x =>
                    x.HoTen.Contains(search) ||
                    x.TenDangNhap.Contains(search));
            }

            var employees = await query
                .OrderByDescending(x => x.NgayTao)
                .Select(u => new Employee
                {
                    Id = u.NguoiDungID,
                    Username = u.TenDangNhap,
                    FullName = u.HoTen,
                    Email = u.Email,
                    PhoneNumber = u.SoDienThoai,
                    Role = u.VaiTro,
                    IsActive = u.DangHoatDong
                })
                .ToListAsync();

            return View(employees);
        }

        [HttpGet]
        public IActionResult Create() => View(new Employee());

        [HttpPost]
        public async Task<IActionResult> Create(Employee model)
        {
            Normalize(model);

            if (string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError(nameof(model.Password), "Mật khẩu không được để trống");
            }

            ValidateRole(model);
            if (!ModelState.IsValid) return View(model);

            if (await _db.NguoiDungs.AnyAsync(u => u.TenDangNhap == model.Username))
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại");
                return View(model);
            }

            var entity = new NguoiDung
            {
                TenDangNhap = model.Username,
                MatKhauMaHoa = HashPasswordSha256(model.Password!),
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
            var entity = await _db.NguoiDungs.AsNoTracking()
                .SingleOrDefaultAsync(x => x.NguoiDungID == id);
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
            Normalize(model);
            ValidateRole(model);
            if (!ModelState.IsValid) return View(model);

            var entity = await _db.NguoiDungs.FindAsync(model.Id);
            if (entity == null) return NotFound();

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
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(currentUserId, out var parsedUserId) && parsedUserId == id)
            {
                TempData["Error"] = "Không thể vô hiệu hóa tài khoản đang đăng nhập";
                return RedirectToAction(nameof(Index));
            }

            var entity = await _db.NguoiDungs.FindAsync(id);
            if (entity != null)
            {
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

        private void ValidateRole(Employee model)
        {
            if (!ValidRoles.Contains(model.Role))
            {
                ModelState.AddModelError(nameof(model.Role), "Vai trò không hợp lệ");
            }
        }

        private static void Normalize(Employee model)
        {
            model.Username = model.Username?.Trim() ?? string.Empty;
            model.FullName = model.FullName?.Trim() ?? string.Empty;
            model.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
            model.PhoneNumber = string.IsNullOrWhiteSpace(model.PhoneNumber) ? null : model.PhoneNumber.Trim();
        }
    }
}
