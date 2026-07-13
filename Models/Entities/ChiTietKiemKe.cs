using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChazhiduWMS.Models.Entities
{
    [Table("ChiTietKiemKe")]
    public class ChiTietKiemKe
    {
        [Key]
        public int ChiTietKiemKeID { get; set; }

        public int PhieuKiemKeID { get; set; }

        public int NguyenLieuID { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SoLuongHeThong { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SoLuongThucTe { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ChenhLech { get; set; }

        [MaxLength(255)]
        public string? GhiChu { get; set; }

        // Navigation properties
        [ForeignKey("PhieuKiemKeID")]
        public PhieuKiemKe? PhieuKiemKe { get; set; }

        [ForeignKey("NguyenLieuID")]
        public NguyenLieu? NguyenLieu { get; set; }
    }
}
