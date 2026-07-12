using System.ComponentModel.DataAnnotations;

namespace ChazhiduWMS.Models
{
    public class ImportOrderDetail
    {
        [Display(Name = "Nguyên liệu")]
        public int NguyenLieuID { get; set; }

        public string? TenNguyenLieu { get; set; }

        public string? DonViTinh { get; set; }

        [Range(0.01, 1000000, ErrorMessage = "Số lượng phải lớn hơn 0")]
        [Display(Name = "Số lượng")]
        public decimal SoLuong { get; set; }

        [Range(0, 1000000000, ErrorMessage = "Đơn giá không hợp lệ")]
        [Display(Name = "Đơn giá nhập")]
        public decimal DonGiaNhap { get; set; }

        public decimal ThanhTien => SoLuong * DonGiaNhap;
    }
}