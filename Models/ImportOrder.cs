using System.ComponentModel.DataAnnotations;

namespace ChazhiduWMS.Models
{
    public class ImportOrder
    {
        public int Id { get; set; }

        [Display(Name = "Mã phiếu")]
        public string MaPhieu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn nhà cung cấp")]
        [Display(Name = "Nhà cung cấp")]
        public int NhaCungCapID { get; set; }

        public string? TenNhaCungCap { get; set; }

        [Display(Name = "Ngày nhập")]
        public DateTime NgayNhap { get; set; } = DateTime.Now;

        [Display(Name = "Tổng tiền")]
        public decimal TongTien { get; set; }

        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = "ChoXacNhan"; // ChoXacNhan | DaXacNhan | DaNhapKho | DaHuy

        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        public string? NguoiTao { get; set; }

        [Display(Name = "Ngày xác nhận")]
        public DateTime? NgayXacNhan { get; set; }

        public List<ImportOrderDetail> Details { get; set; } = new List<ImportOrderDetail>();
    }
}