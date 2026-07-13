using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChazhiduWMS.Models.Entities
{
    [Table("ChiTietPhieuNhap")]
    public class ChiTietPhieuNhap
    {
        [Key]
        public int ChiTietPhieuNhapID { get; set; }

        public int PhieuNhapID { get; set; }

        public int NguyenLieuID { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SoLuong { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGiaNhap { get; set; }

        // Navigation properties
        [ForeignKey("PhieuNhapID")]
        public PhieuNhap? PhieuNhap { get; set; }

        [ForeignKey("NguyenLieuID")]
        public NguyenLieu? NguyenLieu { get; set; }
    }
}
