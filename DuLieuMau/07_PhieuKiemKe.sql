-- Vi du kiem ke phat hien chenh lech: NL0009 (Tra xanh kho) so sach con 25 nhung thuc te dem chi con 23.
INSERT INTO dbo.PhieuKiemKe (MaPhieuKiemKe, NguoiTaoID, TrangThai, GhiChu) VALUES
(N'KK0001', 4, N'DangKiemKe', N'Kiem ke dinh ky thang');
GO

INSERT INTO dbo.ChiTietKiemKe (PhieuKiemKeID, NguyenLieuID, SoLuongHeThong, SoLuongThucTe, GhiChu)
SELECT 1, NguyenLieuID, SoLuongTon, SoLuongTon, NULL FROM dbo.NguyenLieu WHERE NguyenLieuID IN (9, 14, 17);
GO

UPDATE dbo.ChiTietKiemKe SET SoLuongThucTe = 23, GhiChu = N'Hao hut do dong goi' WHERE PhieuKiemKeID = 1 AND NguyenLieuID = 9;
GO

-- Minh chung: hoan tat kiem ke -> ton kho NL0009 duoc dieu chinh ve dung so luong thuc te (23)
EXEC dbo.sp_HoanTatKiemKe @PhieuKiemKeID = 1, @NguoiDungID = 4;
GO
