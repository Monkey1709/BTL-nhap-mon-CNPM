using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChazhiduWMS.Models.Entities
{
    [Table("NhatKyTonKho")]
    public class NhatKyTonKho
    {
        [Key]
        public long NhatKyID { get; set; }

        public int NguyenLieuID { get; set; }

        [Required, MaxLength(20)]
        public string LoaiThayDoi { get; set; } = string.Empty; // NhapKho | XuatKho | DieuChinh

        [Column(TypeName = "decimal(18,2)")]
        public decimal SoLuongThayDoi { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TonTruoc { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TonSau { get; set; }

        [MaxLength(30)]
        public string? LoaiChungTu { get; set; } // PhieuNhap | PhieuXuat | PhieuKiemKe | HuyPhieuXuat

        public int? ChungTuID { get; set; }

        public int? NguoiThucHienID { get; set; }

        public DateTime ThoiDiem { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("NguyenLieuID")]
        public NguyenLieu? NguyenLieu { get; set; }

        [ForeignKey("NguoiThucHienID")]
        public NguoiDung? NguoiThucHien { get; set; }
    }
}
