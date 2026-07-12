using System.ComponentModel.DataAnnotations;

namespace ChazhiduWMS.Models
{
    public class Ingredient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên nguyên liệu không được để trống")]
        [Display(Name = "Tên nguyên liệu")]
        public string Name { get; set; }

        [Display(Name = "Danh mục")]
        public string Category { get; set; }

        [Display(Name = "Đơn vị tính")]
        public string Unit { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Giá nhập")]
        public decimal Price { get; set; }

        [Display(Name = "Số lượng tồn")]
        public int Quantity { get; set; }

        [Display(Name = "Ngưỡng cảnh báo tối thiểu")]
        public int MinThreshold { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Hạn sử dụng")]
        public DateTime? ExpiryDate { get; set; }

        [Display(Name = "Mã nhà cung cấp")]
        public int? SupplierId { get; set; }
    }
}