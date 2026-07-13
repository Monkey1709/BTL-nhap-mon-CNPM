using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChazhiduWMS.Models.Entities
{
    [Table("PhieuXuat")]
    public class PhieuXuat
    {
        [Key]
        public int PhieuXuatID { get; set; }

        [Required, MaxLength(20)]
        public string MaPhieu { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? NoiNhan { get; set; }

        public int NguoiTaoID { get; set; }

        public int? NguoiDuyetID { get; set; }

        public DateTime NgayXuat { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        [Required, MaxLength(20)]
        public string TrangThai { get; set; } = "ChoXacNhan"; // ChoXacNhan | DaXacNhan | DangGiaoHang | HoanTat | GiaoHangThatBai | DaHuy

        [MaxLength(255)]
        public string? GhiChu { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public DateTime? NgayXacNhan { get; set; }

        // Navigation properties
        [ForeignKey("NguoiTaoID")]
        public NguoiDung? NguoiTao { get; set; }

        [ForeignKey("NguoiDuyetID")]
        public NguoiDung? NguoiDuyet { get; set; }

        public ICollection<ChiTietPhieuXuat> ChiTietPhieuXuats { get; set; } = new List<ChiTietPhieuXuat>();
    }
}
