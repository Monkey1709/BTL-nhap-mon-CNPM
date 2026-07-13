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

        public ExportOrdersController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string search)
        {
            var query = _db.PhieuXuats
                .Include(x => x.NguoiTao)
                .Include(x => x.NguoiDuyet)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.MaPhieu.Contains(search) ||
                    (x.NoiNhan != null && x.NoiNhan.Contains(search)));
            }

            var entities = await query.OrderByDescending(x => x.NgayXuat).ToListAsync();

            var exportOrders = entities.Select(e => new ExportOrder
            {
                Id = e.PhieuXuatID,
                MaPhieu = e.MaPhieu,
                MucDichXuat = e.NoiNhan ?? "",
                NguoiNhan = e.NoiNhan,
                NgayXuat = e.NgayXuat,
                TongTien = e.TongTien,
                TrangThai = e.TrangThai,
                GhiChu = e.GhiChu,
                NguoiTao = e.NguoiTao?.HoTen,
                NgayXacNhan = e.NgayXacNhan
            }).ToList();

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

            if (model.Details.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Vui lòng thêm ít nhất một nguyên liệu vào phiếu xuất");
            }

            var trung = model.Details.GroupBy(d => d.NguyenLieuID).Any(g => g.Count() > 1);
            if (trung)
            {
                ModelState.AddModelError(string.Empty, "Một nguyên liệu chỉ được xuất hiện một lần trong phiếu xuất");
            }

            // Kiểm tra tồn kho đủ hàng cho từng dòng
            foreach (var d in model.Details)
            {
                var nl = await _db.NguyenLieus.FindAsync(d.NguyenLieuID);
                if (nl != null && d.SoLuong > nl.SoLuongTon)
                {
                    ModelState.AddModelError(string.Empty,
                        $"'{nl.TenNguyenLieu}' không đủ tồn kho (còn {nl.SoLuongTon} {nl.DonViTinh}, yêu cầu {d.SoLuong})");
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                if (model.Details.Count == 0) model.Details.Add(new ExportOrderDetail());
                return View(model);
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "1");

            // Tạo mã phiếu tự động
            var lastPhieu = await _db.PhieuXuats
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
            // Gọi stored procedure sp_XacNhanPhieuXuat
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "1");

            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC dbo.sp_XacNhanPhieuXuat @PhieuXuatID = {id}, @NguoiDungID = {userId}");
                TempData["Success"] = "Xác nhận xuất kho thành công";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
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
        public async Task<IActionResult> GiaoThatBai(int id)
        {
            // Gọi stored procedure sp_HuyPhieuXuat để hoàn lại tồn kho
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "1");

            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC dbo.sp_HuyPhieuXuat @PhieuXuatID = {id}, @NguoiDungID = {userId}");
                // Đổi trạng thái thành GiaoHangThatBai
                var entity = await _db.PhieuXuats.FindAsync(id);
                if (entity != null)
                {
                    entity.TrangThai = "GiaoHangThatBai";
                    await _db.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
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
                .Where(nl => !nl.DaXoa)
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
    }
}