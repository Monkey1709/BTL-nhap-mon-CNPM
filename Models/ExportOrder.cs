using System.ComponentModel.DataAnnotations;

namespace ChazhiduWMS.Models
{
    public class ExportOrder
    {
        public int Id { get; set; }

        [Display(Name = "Mã phiếu")]
        public string MaPhieu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mục đích xuất")]
        [Display(Name = "Mục đích xuất")]
        public string MucDichXuat { get; set; } = string.Empty;

        [Display(Name = "Người nhận")]
        public string? NguoiNhan { get; set; }

        [Display(Name = "Ngày xuất")]
        public DateTime NgayXuat { get; set; } = DateTime.Now;

        [Display(Name = "Tổng tiền")]
        public decimal TongTien { get; set; }

        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = "ChoXacNhan"; // ChoXacNhan | DaXacNhan | DangGiaoHang | HoanTat | GiaoThatBai | DaHuy

        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        public string? NguoiTao { get; set; }

        [Display(Name = "Ngày xác nhận")]
        public DateTime? NgayXacNhan { get; set; }

        public List<ExportOrderDetail> Details { get; set; } = new List<ExportOrderDetail>();
    }
}