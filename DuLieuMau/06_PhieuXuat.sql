-- 1 phieu xuat da xac nhan thanh cong, 1 phieu con cho xu ly.
INSERT INTO dbo.PhieuXuat (MaPhieu, NoiNhan, NguoiTaoID, TrangThai) VALUES
(N'PX0001', N'Chi nhanh Cau Giay', 3, N'ChoXacNhan'),
(N'PX0002', N'Chi nhanh Thanh Xuan', 3, N'ChoXacNhan');
GO

INSERT INTO dbo.ChiTietPhieuXuat (PhieuXuatID, NguyenLieuID, SoLuong, DonGia) VALUES
(1, 9, 5, 260000),
(1, 14, 10, 55000),
(2, 17, 100, 1500);
GO

-- Minh chung: goi Stored Procedure de xac nhan phieu PX0001 -> ton kho tra xanh kho, tran chau den se giam
EXEC dbo.sp_XacNhanPhieuXuat @PhieuXuatID = 1, @NguoiDungID = 2;
GO
