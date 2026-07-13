using Microsoft.EntityFrameworkCore;
using ChazhiduWMS.Models.Entities;

namespace ChazhiduWMS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<NhaCungCapEntity> NhaCungCaps { get; set; }
        public DbSet<NguyenLieu> NguyenLieus { get; set; }
        public DbSet<PhieuNhap> PhieuNhaps { get; set; }
        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
        public DbSet<PhieuXuat> PhieuXuats { get; set; }
        public DbSet<ChiTietPhieuXuat> ChiTietPhieuXuats { get; set; }
        public DbSet<PhieuKiemKe> PhieuKiemKes { get; set; }
        public DbSet<ChiTietKiemKe> ChiTietKiemKes { get; set; }
        public DbSet<NhatKyTonKho> NhatKyTonKhos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== NguoiDung =====
            modelBuilder.Entity<NguoiDung>(e =>
            {
                e.HasIndex(x => x.TenDangNhap).IsUnique();
                e.Property(x => x.DangHoatDong).HasDefaultValue(true);
                e.Property(x => x.NgayTao).HasDefaultValueSql("SYSDATETIME()");
            });

            // ===== DanhMuc =====
            modelBuilder.Entity<DanhMuc>(e =>
            {
                e.HasIndex(x => x.TenDanhMuc).IsUnique();
                e.Property(x => x.DangSuDung).HasDefaultValue(true);
            });

            // ===== NhaCungCap =====
            modelBuilder.Entity<NhaCungCapEntity>(e =>
            {
                e.ToTable("NhaCungCap");
                e.HasKey(x => x.NhaCungCapID);
                e.Property(x => x.TrangThai).HasDefaultValue("HoatDong");
                e.Property(x => x.NgayTao).HasDefaultValueSql("SYSDATETIME()");
            });

            // ===== NguyenLieu =====
            modelBuilder.Entity<NguyenLieu>(e =>
            {
                // Bảng NguyenLieu có trigger, cần tắt OUTPUT clause
                e.ToTable(t => t.UseSqlOutputClause(false));
                e.HasIndex(x => x.MaNguyenLieu).IsUnique();
                e.HasIndex(x => x.DanhMucID);
                e.HasIndex(x => x.NhaCungCapID);
                e.Property(x => x.SoLuongTon).HasDefaultValue(0m);
                e.Property(x => x.NguongToiThieu).HasDefaultValue(0m);
                e.Property(x => x.DangSuDung).HasDefaultValue(true);
                e.Property(x => x.DaXoa).HasDefaultValue(false);
                e.Property(x => x.NgayTao).HasDefaultValueSql("SYSDATETIME()");

                e.HasOne(x => x.DanhMuc)
                    .WithMany(d => d.NguyenLieus)
                    .HasForeignKey(x => x.DanhMucID)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.NhaCungCap)
                    .WithMany(n => n.NguyenLieus)
                    .HasForeignKey(x => x.NhaCungCapID)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== PhieuNhap =====
            modelBuilder.Entity<PhieuNhap>(e =>
            {
                e.HasIndex(x => x.MaPhieu).IsUnique();
                e.Property(x => x.TongTien).HasDefaultValue(0m);
                e.Property(x => x.TrangThai).HasDefaultValue("ChoXacNhan");
                e.Property(x => x.NgayNhap).HasDefaultValueSql("SYSDATETIME()");
                e.Property(x => x.NgayTao).HasDefaultValueSql("SYSDATETIME()");

                e.HasOne(x => x.NhaCungCap)
                    .WithMany()
                    .HasForeignKey(x => x.NhaCungCapID)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.NguoiTao)
                    .WithMany()
                    .HasForeignKey(x => x.NguoiTaoID)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== ChiTietPhieuNhap =====
            modelBuilder.Entity<ChiTietPhieuNhap>(e =>
            {
                e.HasIndex(x => new { x.PhieuNhapID, x.NguyenLieuID }).IsUnique();
                e.HasIndex(x => x.NguyenLieuID);

                e.HasOne(x => x.PhieuNhap)
                    .WithMany(p => p.ChiTietPhieuNhaps)
                    .HasForeignKey(x => x.PhieuNhapID)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.NguyenLieu)
                    .WithMany()
                    .HasForeignKey(x => x.NguyenLieuID)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== PhieuXuat =====
            modelBuilder.Entity<PhieuXuat>(e =>
            {
                e.HasIndex(x => x.MaPhieu).IsUnique();
                e.Property(x => x.TongTien).HasDefaultValue(0m);
                e.Property(x => x.TrangThai).HasDefaultValue("ChoXacNhan");
                e.Property(x => x.NgayXuat).HasDefaultValueSql("SYSDATETIME()");
                e.Property(x => x.NgayTao).HasDefaultValueSql("SYSDATETIME()");

                e.HasOne(x => x.NguoiTao)
                    .WithMany()
                    .HasForeignKey(x => x.NguoiTaoID)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.NguoiDuyet)
                    .WithMany()
                    .HasForeignKey(x => x.NguoiDuyetID)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== ChiTietPhieuXuat =====
            modelBuilder.Entity<ChiTietPhieuXuat>(e =>
            {
                e.HasIndex(x => new { x.PhieuXuatID, x.NguyenLieuID }).IsUnique();
                e.HasIndex(x => x.NguyenLieuID);
                e.Property(x => x.DonGia).HasDefaultValue(0m);

                e.HasOne(x => x.PhieuXuat)
                    .WithMany(p => p.ChiTietPhieuXuats)
                    .HasForeignKey(x => x.PhieuXuatID)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.NguyenLieu)
                    .WithMany()
                    .HasForeignKey(x => x.NguyenLieuID)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== PhieuKiemKe =====
            modelBuilder.Entity<PhieuKiemKe>(e =>
            {
                e.HasIndex(x => x.MaPhieuKiemKe).IsUnique();
                e.Property(x => x.TrangThai).HasDefaultValue("DangKiemKe");
                e.Property(x => x.NgayKiemKe).HasDefaultValueSql("SYSDATETIME()");

                e.HasOne(x => x.NguoiTao)
                    .WithMany()
                    .HasForeignKey(x => x.NguoiTaoID)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== ChiTietKiemKe =====
            modelBuilder.Entity<ChiTietKiemKe>(e =>
            {
                e.HasIndex(x => new { x.PhieuKiemKeID, x.NguyenLieuID }).IsUnique();
                e.Property(x => x.ChenhLech)
                    .HasComputedColumnSql("[SoLuongThucTe] - [SoLuongHeThong]", stored: true);

                e.HasOne(x => x.PhieuKiemKe)
                    .WithMany(p => p.ChiTietKiemKes)
                    .HasForeignKey(x => x.PhieuKiemKeID)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.NguyenLieu)
                    .WithMany()
                    .HasForeignKey(x => x.NguyenLieuID)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== NhatKyTonKho =====
            modelBuilder.Entity<NhatKyTonKho>(e =>
            {
                e.HasIndex(x => x.NguyenLieuID);
                e.HasIndex(x => x.ThoiDiem);
                e.Property(x => x.ThoiDiem).HasDefaultValueSql("SYSDATETIME()");

                e.HasOne(x => x.NguyenLieu)
                    .WithMany()
                    .HasForeignKey(x => x.NguyenLieuID)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.NguoiThucHien)
                    .WithMany()
                    .HasForeignKey(x => x.NguoiThucHienID)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
