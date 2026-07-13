using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChazhiduWMS.Models.Entities
{
    [Table("DanhMuc")]
    public class DanhMuc
    {
        [Key]
        public int DanhMucID { get; set; }

        [Required, MaxLength(100)]
        public string TenDanhMuc { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? MoTa { get; set; }

        public bool DangSuDung { get; set; } = true;

        public ICollection<NguyenLieu> NguyenLieus { get; set; } = new List<NguyenLieu>();
    }
}
