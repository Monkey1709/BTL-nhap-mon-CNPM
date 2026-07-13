using ChazhiduWMS.Models;

namespace ChazhiduWMS.Data
{
    /// <summary>
    /// Kho dữ liệu giả dùng chung cho các controller khi chưa kết nối CSDL thật.
    /// Sau này khi tích hợp Entity Framework / ADO.NET, có thể thay thế bằng DbContext
    /// mà không cần đổi logic ở các Controller (chỉ đổi nơi lấy dữ liệu).
    /// </summary>
    public static class FakeDataStore
    {
        public static List<Supplier> Suppliers { get; } = new List<Supplier>
        {
            new Supplier { Id = 1, TenNhaCungCap = "Công ty Trà hoa Sông Hồng", NguoiLienHe = "Lê Văn A", SoDienThoai = "0911111111", Email = "contact@songhongtea.vn", DiaChi = "Hà Nội", TrangThai = "HoatDong", NgayTao = DateTime.Now.AddMonths(-6) },
            new Supplier { Id = 2, TenNhaCungCap = "HTX Dược liệu Tam Đảo", NguoiLienHe = "Phạm Thị B", SoDienThoai = "0911111112", Email = "sales@tamdaoherb.vn", DiaChi = "Vĩnh Phúc", TrangThai = "HoatDong", NgayTao = DateTime.Now.AddMonths(-5) },
            new Supplier { Id = 3, TenNhaCungCap = "Công ty Bao bì Xanh", NguoiLienHe = "Hoàng Văn C", SoDienThoai = "0911111113", Email = "info@baobixanh.vn", DiaChi = "Hà Nội", TrangThai = "HoatDong", NgayTao = DateTime.Now.AddMonths(-4) },
            new Supplier { Id = 4, TenNhaCungCap = "Công ty Siro Việt", NguoiLienHe = "Ngô Thị D", SoDienThoai = "0911111114", Email = "contact@siroviet.vn", DiaChi = "Bắc Ninh", TrangThai = "HoatDong", NgayTao = DateTime.Now.AddMonths(-3) },
            new Supplier { Id = 5, TenNhaCungCap = "Nhà cung cấp ngừng hợp tác", NguoiLienHe = "Vũ Văn E", SoDienThoai = "0911111115", Email = "old@supplier.vn", DiaChi = "Hải Phòng", TrangThai = "NgungHopTac", NgayTao = DateTime.Now.AddMonths(-12) },
        };

        public static List<Material> Materials { get; } = new List<Material>
        {
            new Material { Id = 1, MaNguyenLieu = "NL001", TenNguyenLieu = "Trà hoa nhài khô", DonViTinh = "kg", GiaNhap = 250000, SoLuongTon = 48, NguongToiThieu = 10 },
            new Material { Id = 2, MaNguyenLieu = "NL002", TenNguyenLieu = "Trà hoa cúc khô", DonViTinh = "kg", GiaNhap = 220000, SoLuongTon = 32, NguongToiThieu = 10 },
            new Material { Id = 3, MaNguyenLieu = "NL003", TenNguyenLieu = "Hoa hồng khô", DonViTinh = "kg", GiaNhap = 300000, SoLuongTon = 15, NguongToiThieu = 8 },
            new Material { Id = 4, MaNguyenLieu = "NL004", TenNguyenLieu = "Cam thảo lát", DonViTinh = "kg", GiaNhap = 120000, SoLuongTon = 20, NguongToiThieu = 5 },
            new Material { Id = 5, MaNguyenLieu = "NL005", TenNguyenLieu = "Siro đường phèn", DonViTinh = "lít", GiaNhap = 65000, SoLuongTon = 60, NguongToiThieu = 15 },
            new Material { Id = 6, MaNguyenLieu = "NL006", TenNguyenLieu = "Túi lọc trà giấy", DonViTinh = "cái", GiaNhap = 500, SoLuongTon = 5000, NguongToiThieu = 500 },
            new Material { Id = 7, MaNguyenLieu = "NL007", TenNguyenLieu = "Hộp giấy đóng gói", DonViTinh = "cái", GiaNhap = 2500, SoLuongTon = 1200, NguongToiThieu = 200 },
        };

        public static List<ImportOrder> ImportOrders { get; } = new List<ImportOrder>();

        private static int _nextImportOrderId = 1;
        public static int GetNextImportOrderId() => _nextImportOrderId++;
        public static List<ExportOrder> ExportOrders { get; } = new List<ExportOrder>();

        private static int _nextExportOrderId = 1;
        public static int GetNextExportOrderId() => _nextExportOrderId++;
    }
}