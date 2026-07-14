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
    public class ExportOrdersController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<ExportOrdersController> _logger;

        public ExportOrdersController(AppDbContext db, ILogger<ExportOrdersController> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var query = _db.PhieuXuats.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x =>
                    x.MaPhieu.Contains(search) ||
                    (x.NoiNhan != null && x.NoiNhan.Contains(search)));
            }

            var exportOrders = await query
                .OrderByDescending(x => x.NgayXuat)
                .Select(e => new ExportOrder
                {
                    Id = e.PhieuXuatID,
                    MaPhieu = e.MaPhieu,
                    MucDichXuat = e.NoiNhan ?? string.Empty,
                    NguoiNhan = e.NoiNhan,
                    NgayXuat = e.NgayXuat,
                    TongTien = e.TongTien,
                    TrangThai = e.TrangThai,
                    GhiChu = e.GhiChu,
                    NguoiTao = e.NguoiTao != null ? e.NguoiTao.HoTen : null,
                    NgayXacNhan = e.NgayXacNhan
                })
                .ToListAsync();

            return View(exportOrders);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            var model = new ExportOrder();
            model.Details.Add(new ExportOrderDetail());
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ExportOrder model)
        {
            model.Details = model.Details?
                .Where(d => d.NguyenLieuID > 0 && d.SoLuong > 0)
                .ToList() ?? new List<ExportOrderDetail>();
            RevalidateDetails(model);

            if (model.Details.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Vui lòng thêm ít nhất một nguyên liệu vào phiếu xuất");
            }

            var trung = model.Details.GroupBy(d => d.NguyenLieuID).Any(g => g.Count() > 1);
            if (trung)
            {
                ModelState.AddModelError(string.Empty, "Một nguyên liệu chỉ được xuất hiện một lần trong phiếu xuất");
            }

            var materialIds = model.Details.Select(d => d.NguyenLieuID).Distinct().ToList();
            var materials = await _db.NguyenLieus
                .AsNoTracking()
                .Where(nl => materialIds.Contains(nl.NguyenLieuID) && !nl.DaXoa && nl.DangSuDung)
                .Select(nl => new
                {
                    nl.NguyenLieuID,
                    nl.TenNguyenLieu,
                    nl.SoLuongTon,
                    nl.DonViTinh
                })
                .ToDictionaryAsync(nl => nl.NguyenLieuID);

            if (materials.Count != materialIds.Count)
            {
                ModelState.AddModelError(string.Empty, "Phiếu xuất chứa nguyên liệu không tồn tại hoặc đã ngừng sử dụng");
            }

            foreach (var detail in model.Details)
            {
                if (materials.TryGetValue(detail.NguyenLieuID, out var material) && detail.SoLuong > material.SoLuongTon)
                {
                    ModelState.AddModelError(string.Empty,
                        $"'{material.TenNguyenLieu}' không đủ tồn kho (còn {material.SoLuongTon} {material.DonViTinh}, yêu cầu {detail.SoLuong})");
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                if (model.Details.Count == 0) model.Details.Add(new ExportOrderDetail());
                return View(model);
            }

            if (!TryGetCurrentUserId(out var userId)) return Challenge();

            var lastPhieu = await _db.PhieuXuats
                .AsNoTracking()
                .OrderByDescending(x => x.PhieuXuatID)
                .Select(x => x.MaPhieu)
                .FirstOrDefaultAsync();

            int nextNum = 1;
            if (!string.IsNullOrEmpty(lastPhieu) && lastPhieu.StartsWith("PX"))
            {
                int.TryParse(lastPhieu[2..], out nextNum);
                nextNum++;
            }

            var phieuXuat = new PhieuXuat
            {
                MaPhieu = $"PX{nextNum:D4}",
                NoiNhan = model.MucDichXuat,
                NguoiTaoID = userId,
                TrangThai = "ChoXacNhan",
                GhiChu = model.GhiChu,
                TongTien = model.Details.Sum(d => d.SoLuong * d.DonGiaXuat)
            };

            foreach (var d in model.Details)
            {
                phieuXuat.ChiTietPhieuXuats.Add(new ChiTietPhieuXuat
                {
                    NguyenLieuID = d.NguyenLieuID,
                    SoLuong = d.SoLuong,
                    DonGia = d.DonGiaXuat
                });
            }

            _db.PhieuXuats.Add(phieuXuat);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã tạo phiếu xuất {phieuXuat.MaPhieu} thành công";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var entity = await _db.PhieuXuats
                .AsNoTracking()
                .Include(x => x.NguoiTao)
                .Include(x => x.NguoiDuyet)
                .Include(x => x.ChiTietPhieuXuats)
                    .ThenInclude(ct => ct.NguyenLieu)
                .FirstOrDefaultAsync(x => x.PhieuXuatID == id);

            if (entity == null) return NotFound();

            var model = new ExportOrder
            {
                Id = entity.PhieuXuatID,
                MaPhieu = entity.MaPhieu,
                MucDichXuat = entity.NoiNhan ?? "",
                NguoiNhan = entity.NoiNhan,
                NgayXuat = entity.NgayXuat,
                TongTien = entity.TongTien,
                TrangThai = entity.TrangThai,
                GhiChu = entity.GhiChu,
                NguoiTao = entity.NguoiTao?.HoTen,
                NgayXacNhan = entity.NgayXacNhan,
                Details = entity.ChiTietPhieuXuats.Select(ct => new ExportOrderDetail
                {
                    NguyenLieuID = ct.NguyenLieuID,
                    TenNguyenLieu = ct.NguyenLieu?.TenNguyenLieu,
                    DonViTinh = ct.NguyenLieu?.DonViTinh,
                    SoLuong = ct.SoLuong,
                    DonGiaXuat = ct.DonGia
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,QuanLyKho")]
        public async Task<IActionResult> XacNhan(int id)
        {
            if (!TryGetCurrentUserId(out var userId)) return Challenge();

            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC dbo.sp_XacNhanPhieuXuat @PhieuXuatID = {id}, @NguoiDungID = {userId}");
                TempData["Success"] = "Xác nhận xuất kho thành công";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Không thể xác nhận phiếu xuất {PhieuXuatID}", id);
                TempData["Error"] = "Không thể xác nhận xuất kho. Vui lòng kiểm tra trạng thái phiếu và tồn kho";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,QuanLyKho")]
        public async Task<IActionResult> GiaoHang(int id)
        {
            var entity = await _db.PhieuXuats.FindAsync(id);
            if (entity != null && entity.TrangThai == "DaXacNhan")
            {
                entity.TrangThai = "DangGiaoHang";
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,QuanLyKho")]
        public async Task<IActionResult> HoanTat(int id)
        {
            var entity = await _db.PhieuXuats.FindAsync(id);
            if (entity != null && entity.TrangThai == "DangGiaoHang")
            {
                entity.TrangThai = "HoanTat";
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,QuanLyKho")]
        public async Task<IActionResult> GiaoThatBai(int id)
        {
            if (!TryGetCurrentUserId(out var userId)) return Challenge();

            try
            {
                await using var transaction = await _db.Database.BeginTransactionAsync();
                await _db.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC dbo.sp_HuyPhieuXuat @PhieuXuatID = {id}, @NguoiDungID = {userId}");
                var entity = await _db.PhieuXuats.FindAsync(id);
                if (entity == null || entity.TrangThai != "DaHuy")
                {
                    throw new InvalidOperationException("Trạng thái phiếu xuất không hợp lệ");
                }

                entity.TrangThai = "GiaoHangThatBai";
                await _db.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Không thể xử lý giao thất bại cho phiếu xuất {PhieuXuatID}", id);
                TempData["Error"] = "Không thể xử lý giao hàng thất bại. Vui lòng thử lại";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Huy(int id)
        {
            var entity = await _db.PhieuXuats.FindAsync(id);
            if (entity != null && entity.TrangThai == "ChoXacNhan")
            {
                entity.TrangThai = "DaHuy";
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdowns()
        {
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

        private void RevalidateDetails(ExportOrder model)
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
