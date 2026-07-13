using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChazhiduWMS.Models.Entities
{
    [Table("NguyenLieu")]
    public class NguyenLieu
    {
        [Key]
        public int NguyenLieuID { get; set; }

        [Required, MaxLength(20)]
        public string MaNguyenLieu { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string TenNguyenLieu { get; set; } = string.Empty;

        public int DanhMucID { get; set; }

        public int? NhaCungCapID { get; set; }

        [Required, MaxLength(20)]
        public string DonViTinh { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaNhap { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SoLuongTon { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NguongToiThieu { get; set; }

        public DateTime? HanSuDung { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? NhietDoToiThieu { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? NhietDoToiDa { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? DoAmToiThieu { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? DoAmToiDa { get; set; }

        [MaxLength(255)]
        public string? MoTa { get; set; }

        public bool DangSuDung { get; set; } = true;

        public bool DaXoa { get; set; } = false;

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public DateTime? NgayCapNhat { get; set; }

        // Navigation properties
        [ForeignKey("DanhMucID")]
        public DanhMuc? DanhMuc { get; set; }

        [ForeignKey("NhaCungCapID")]
        public NhaCungCapEntity? NhaCungCap { get; set; }
    }
}
