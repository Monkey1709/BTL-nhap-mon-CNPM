using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChazhiduWMS.Models.Entities
{
    [Table("ChiTietPhieuXuat")]
    public class ChiTietPhieuXuat
    {
        [Key]
        public int ChiTietPhieuXuatID { get; set; }

        public int PhieuXuatID { get; set; }

        public int NguyenLieuID { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SoLuong { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; }

        // Navigation properties
        [ForeignKey("PhieuXuatID")]
        public PhieuXuat? PhieuXuat { get; set; }

        [ForeignKey("NguyenLieuID")]
        public NguyenLieu? NguyenLieu { get; set; }
    }
}
