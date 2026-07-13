using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ChazhiduWMS.Data;
using ChazhiduWMS.Models;
using ChazhiduWMS.Models.Entities;
using System.Security.Claims;

namespace ChazhiduWMS.Controllers
{
    [Authorize]
    public class ImportOrdersController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<ImportOrdersController> _logger;

        public ImportOrdersController(AppDbContext db, ILogger<ImportOrdersController> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var query = _db.PhieuNhaps.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x =>
                    x.MaPhieu.Contains(search) ||
                    (x.NhaCungCap != null && x.NhaCungCap.TenNhaCungCap.Contains(search)));
            }

            var importOrders = await query
                .OrderByDescending(x => x.NgayNhap)
                .Select(e => new ImportOrder
                {
                    Id = e.PhieuNhapID,
                    MaPhieu = e.MaPhieu,
                    NhaCungCapID = e.NhaCungCapID,
                    TenNhaCungCap = e.NhaCungCap != null ? e.NhaCungCap.TenNhaCungCap : null,
                    NgayNhap = e.NgayNhap,
                    TongTien = e.TongTien,
                    TrangThai = e.TrangThai,
                    GhiChu = e.GhiChu,
                    NguoiTao = e.NguoiTao != null ? e.NguoiTao.HoTen : null,
                    NgayXacNhan = e.NgayXacNhan
                })
                .ToListAsync();

            return View(importOrders);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();

            var model = new ImportOrder();
            model.Details.Add(new ImportOrderDetail());
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ImportOrder model)
        {
            model.Details = model.Details?
                .Where(d => d.NguyenLieuID > 0 && d.SoLuong > 0)
                .ToList() ?? new List<ImportOrderDetail>();
            RevalidateDetails(model);

            if (model.Details.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Vui lòng thêm ít nhất một nguyên liệu vào phiếu nhập");
            }

            var trung = model.Details.GroupBy(d => d.NguyenLieuID).Any(g => g.Count() > 1);
            if (trung)
            {
                ModelState.AddModelError(string.Empty, "Một nguyên liệu chỉ được xuất hiện một lần trong phiếu nhập");
            }

            if (!await _db.NhaCungCaps.AsNoTracking().AnyAsync(s =>
                    s.NhaCungCapID == model.NhaCungCapID && s.TrangThai == "HoatDong"))
            {
                ModelState.AddModelError(nameof(model.NhaCungCapID), "Nhà cung cấp không tồn tại hoặc đã ngừng hợp tác");
            }

            var materialIds = model.Details.Select(d => d.NguyenLieuID).Distinct().ToList();
            var validMaterialCount = await _db.NguyenLieus.AsNoTracking().CountAsync(nl =>
                materialIds.Contains(nl.NguyenLieuID) && !nl.DaXoa && nl.DangSuDung);

            if (validMaterialCount != materialIds.Count)
            {
                ModelState.AddModelError(string.Empty, "Phiếu nhập chứa nguyên liệu không tồn tại hoặc đã ngừng sử dụng");
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                if (model.Details.Count == 0) model.Details.Add(new ImportOrderDetail());
                return View(model);
            }

            if (!TryGetCurrentUserId(out var userId)) return Challenge();

            var lastPhieu = await _db.PhieuNhaps
                .AsNoTracking()
                .OrderByDescending(x => x.PhieuNhapID)
                .Select(x => x.MaPhieu)
                .FirstOrDefaultAsync();

            int nextNum = 1;
            if (!string.IsNullOrEmpty(lastPhieu) && lastPhieu.StartsWith("PN"))
            {
                int.TryParse(lastPhieu[2..], out nextNum);
                nextNum++;
            }

            var phieuNhap = new PhieuNhap
            {
                MaPhieu = $"PN{nextNum:D4}",
                NhaCungCapID = model.NhaCungCapID,
                NguoiTaoID = userId,
                TrangThai = "ChoXacNhan",
                GhiChu = model.GhiChu,
                TongTien = model.Details.Sum(d => d.SoLuong * d.DonGiaNhap)
            };

            foreach (var d in model.Details)
            {
                phieuNhap.ChiTietPhieuNhaps.Add(new ChiTietPhieuNhap
                {
                    NguyenLieuID = d.NguyenLieuID,
                    SoLuong = d.SoLuong,
                    DonGiaNhap = d.DonGiaNhap
                });
            }

            _db.PhieuNhaps.Add(phieuNhap);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã tạo phiếu nhập {phieuNhap.MaPhieu} thành công";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var entity = await _db.PhieuNhaps
                .AsNoTracking()
                .Include(x => x.NhaCungCap)
                .Include(x => x.NguoiTao)
                .Include(x => x.ChiTietPhieuNhaps)
                    .ThenInclude(ct => ct.NguyenLieu)
                .FirstOrDefaultAsync(x => x.PhieuNhapID == id);

            if (entity == null) return NotFound();

            var model = new ImportOrder
            {
                Id = entity.PhieuNhapID,
                MaPhieu = entity.MaPhieu,
                NhaCungCapID = entity.NhaCungCapID,
                TenNhaCungCap = entity.NhaCungCap?.TenNhaCungCap,
                NgayNhap = entity.NgayNhap,
                TongTien = entity.TongTien,
                TrangThai = entity.TrangThai,
                GhiChu = entity.GhiChu,
                NguoiTao = entity.NguoiTao?.HoTen,
                NgayXacNhan = entity.NgayXacNhan,
                Details = entity.ChiTietPhieuNhaps.Select(ct => new ImportOrderDetail
                {
                    NguyenLieuID = ct.NguyenLieuID,
                    TenNguyenLieu = ct.NguyenLieu?.TenNguyenLieu,
                    DonViTinh = ct.NguyenLieu?.DonViTinh,
                    SoLuong = ct.SoLuong,
                    DonGiaNhap = ct.DonGiaNhap
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,QuanLyKho")]
        public async Task<IActionResult> XacNhan(int id)
        {
            var entity = await _db.PhieuNhaps.FindAsync(id);
            if (entity != null && entity.TrangThai == "ChoXacNhan")
            {
                entity.TrangThai = "DaXacNhan";
                entity.NgayXacNhan = DateTime.Now;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,QuanLyKho")]
        public async Task<IActionResult> NhapKho(int id)
        {
            if (!TryGetCurrentUserId(out var userId)) return Challenge();

            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC dbo.sp_XacNhanPhieuNhap @PhieuNhapID = {id}, @NguoiDungID = {userId}");
                TempData["Success"] = "Xác nhận nhập kho thành công";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Không thể nhập kho phiếu {PhieuNhapID}", id);
                TempData["Error"] = "Không thể nhập kho. Vui lòng kiểm tra trạng thái phiếu và thử lại";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Huy(int id)
        {
            var entity = await _db.PhieuNhaps.FindAsync(id);
            if (entity != null && entity.TrangThai is "ChoXacNhan" or "DaXacNhan")
            {
                entity.TrangThai = "DaHuy";
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdowns()
        {
            ViewBag.Suppliers = await _db.NhaCungCaps
                .AsNoTracking()
                .Where(s => s.TrangThai == "HoatDong")
                .OrderBy(s => s.TenNhaCungCap)
                .Select(s => new Supplier
                {
                    Id = s.NhaCungCapID,
                    TenNhaCungCap = s.TenNhaCungCap
                })
                .ToListAsync();

            ViewBag.Materials = await _db.NguyenLieus
                .AsNoTracking()
                .Where(nl => !nl.DaXoa && nl.DangSuDung)
                .OrderBy(nl => nl.TenNguyenLieu)
                .Select(nl => new Material
                {
                    Id = nl.NguyenLieuID,
                    MaNguyenLieu = nl.MaNguyenLieu,
                    TenNguyenLieu = nl.TenNguyenLieu,
                    DonViTinh = nl.DonViTinh,
                    GiaNhap = nl.GiaNhap,
                    SoLuongTon = nl.SoLuongTon,
                    NguongToiThieu = nl.NguongToiThieu
                })
                .ToListAsync();
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
        }

        private void RevalidateDetails(ImportOrder model)
        {
            var keys = ModelState.Keys
                .Where(key => key.StartsWith($"{nameof(model.Details)}[", StringComparison.Ordinal))
                .ToList();

            foreach (var key in keys)
            {
                ModelState.Remove(key);
            }

            for (var i = 0; i < model.Details.Count; i++)
            {
                TryValidateModel(model.Details[i], $"{nameof(model.Details)}[{i}]");
            }
        }
    }
}
