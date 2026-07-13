using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChazhiduWMS.Models.Entities
{
    [Table("NhaCungCap")]
    public class NhaCungCapEntity
    {
        [Key]
        public int NhaCungCapID { get; set; }

        [Required, MaxLength(150)]
        public string TenNhaCungCap { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? NguoiLienHe { get; set; }

        [MaxLength(20)]
        public string? SoDienThoai { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(255)]
        public string? DiaChi { get; set; }

        [Required, MaxLength(20)]
        public string TrangThai { get; set; } = "HoatDong"; // HoatDong | NgungHopTac

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public ICollection<NguyenLieu> NguyenLieus { get; set; } = new List<NguyenLieu>();
    }
}
