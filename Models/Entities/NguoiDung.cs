using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChazhiduWMS.Models.Entities
{
    [Table("NguoiDung")]
    public class NguoiDung
    {
        [Key]
        public int NguoiDungID { get; set; }

        [Required, MaxLength(50)]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required]
        public byte[] MatKhauMaHoa { get; set; } = Array.Empty<byte>();

        [Required, MaxLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? SoDienThoai { get; set; }

        [Required, MaxLength(20)]
        public string VaiTro { get; set; } = "NhanVienKho"; // Admin | QuanLyKho | NhanVienKho | KeToan

        public bool DangHoatDong { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public DateTime? NgayCapNhat { get; set; }
    }
}
