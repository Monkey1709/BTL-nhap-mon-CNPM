using ChazhiduWMS.Models.Entities;

namespace ChazhiduWMS.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TongNguyenLieu { get; set; }
        public int NguyenLieuSapHet { get; set; }
        public int NguyenLieuSapHetHan { get; set; }
        public int TongPhieuNhap { get; set; }
        public int TongPhieuXuat { get; set; }
        public decimal TongGiaTriNhap { get; set; }
        public decimal TongGiaTriXuat { get; set; }

        public List<NguyenLieu> DanhSachSapHet { get; set; } = new();
        public List<NguyenLieu> DanhSachSapHetHan { get; set; } = new();
        public List<PhieuNhap> PhieuNhapGanDay { get; set; } = new();
        public List<PhieuXuat> PhieuXuatGanDay { get; set; } = new();
    }
}
