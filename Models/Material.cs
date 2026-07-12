namespace ChazhiduWMS.Models
{
    public class Material
    {
        public int Id { get; set; }
        public string MaNguyenLieu { get; set; } = string.Empty;
        public string TenNguyenLieu { get; set; } = string.Empty;
        public string DonViTinh { get; set; } = string.Empty;
        public decimal GiaNhap { get; set; }
        public decimal SoLuongTon { get; set; }
        public decimal NguongToiThieu { get; set; }
    }
}