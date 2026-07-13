using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChazhiduWMS.Models.Entities
{
    [Table("PhieuNhap")]
    public class PhieuNhap
    {
        [Key]
        public int PhieuNhapID { get; set; }

        [Required, MaxLength(20)]
        public string MaPhieu { get; set; } = string.Empty;

        public int NhaCungCapID { get; set; }

        public int NguoiTaoID { get; set; }

        public DateTime NgayNhap { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        [Required, MaxLength(20)]
        public string TrangThai { get; set; } = "ChoXacNhan"; // ChoXacNhan | DaXacNhan | DaNhapKho | DaHuy

        [MaxLength(255)]
        public string? GhiChu { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public DateTime? NgayXacNhan { get; set; }

        // Navigation properties
        [ForeignKey("NhaCungCapID")]
        public NhaCungCapEntity? NhaCungCap { get; set; }

        [ForeignKey("NguoiTaoID")]
        public NguoiDung? NguoiTao { get; set; }

        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();
    }
}
