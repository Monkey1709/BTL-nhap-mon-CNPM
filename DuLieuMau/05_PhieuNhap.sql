-- 1 phieu nhap da xac nhan (de minh chung so lieu ton kho da duoc cong qua Stored Procedure)
-- va 1 phieu con dang cho xac nhan.
INSERT INTO dbo.PhieuNhap (MaPhieu, NhaCungCapID, NguoiTaoID, TrangThai) VALUES
(N'PN0001', 1, 3, N'ChoXacNhan'),
(N'PN0002', 2, 3, N'ChoXacNhan');
GO

INSERT INTO dbo.ChiTietPhieuNhap (PhieuNhapID, NguyenLieuID, SoLuong, DonGiaNhap) VALUES
(1, 1, 10, 245000),
(1, 2, 5,  318000),
(2, 6, 8,  178000),
(2, 7, 6,  148000);
GO

-- Minh chung: goi Stored Procedure de xac nhan phieu PN0001 -> ton kho hoa cuc kho, hoa hong kho se tang
EXEC dbo.sp_XacNhanPhieuNhap @PhieuNhapID = 1, @NguoiDungID = 2;
GO
