using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChazhiduWMS.Models.Entities
{
    [Table("PhieuKiemKe")]
    public class PhieuKiemKe
    {
        [Key]
        public int PhieuKiemKeID { get; set; }

        [Required, MaxLength(20)]
        public string MaPhieuKiemKe { get; set; } = string.Empty;

        public DateTime NgayKiemKe { get; set; } = DateTime.Now;

        public int NguoiTaoID { get; set; }

        [Required, MaxLength(20)]
        public string TrangThai { get; set; } = "DangKiemKe"; // DangKiemKe | HoanTat

        [MaxLength(255)]
        public string? GhiChu { get; set; }

        // Navigation properties
        [ForeignKey("NguoiTaoID")]
        public NguoiDung? NguoiTao { get; set; }

        public ICollection<ChiTietKiemKe> ChiTietKiemKes { get; set; } = new List<ChiTietKiemKe>();
    }
}
