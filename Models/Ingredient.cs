using System.ComponentModel.DataAnnotations;

namespace ChazhiduWMS.Models
{
    public class Ingredient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên nguyên liệu không được để trống")]
        [Display(Name = "Tên nguyên liệu")]
        [MaxLength(150, ErrorMessage = "Tên nguyên liệu không được vượt quá 150 ký tự")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Danh mục không được để trống")]
        [Display(Name = "Danh mục")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Đơn vị tính không được để trống")]
        [MaxLength(20, ErrorMessage = "Đơn vị tính không được vượt quá 20 ký tự")]
        [Display(Name = "Đơn vị tính")]
        public string Unit { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Giá nhập")]
        public decimal Price { get; set; }

        [Display(Name = "Số lượng tồn")]
        [Range(0, double.MaxValue, ErrorMessage = "Số lượng tồn phải lớn hơn hoặc bằng 0")]
        public decimal Quantity { get; set; }

        [Display(Name = "Ngưỡng cảnh báo tối thiểu")]
        [Range(0, double.MaxValue, ErrorMessage = "Ngưỡng tối thiểu phải lớn hơn hoặc bằng 0")]
        public decimal MinThreshold { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Hạn sử dụng")]
        public DateTime? ExpiryDate { get; set; }

        [Display(Name = "Mã nhà cung cấp")]
        public int? SupplierId { get; set; }
    }
}
