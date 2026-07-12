/*

MINH CHUNG - CHAY SAU KHI DA CO DU LIEU MAU (QuanLyKho_Chazhidu_Full.sql
hoac sau khi Publish + Post-Deployment da chay xong)

Muc dich: tao ra cac ket qua/thong bao ro rang de CHUP ANH lam minh chung
nop bai cho giao vien. Chay tung khoi (Ctrl+Enter tren tung phan) de de
quan sat ket qua rieng.

*/

USE QuanLyKho_Chazhidu;
GO

-- 1) MINH CHUNG RANG BUOC DU LIEU (CHECK CONSTRAINT)
--    Thu them nguyen lieu voi gia am -> phai bi CHAN ngay tai tang CSDL.

BEGIN TRY
    INSERT INTO dbo.NguyenLieu (MaNguyenLieu, TenNguyenLieu, DanhMucID, DonViTinh, GiaNhap, SoLuongTon, NguongToiThieu)
    VALUES (N'TEST001', N'Nguyen lieu gia am (test)', 1, N'kg', -50000, 10, 5);

    PRINT N'LOI: cau lenh nay le ra phai bi chan!';
END TRY
BEGIN CATCH
    PRINT N'== MINH CHUNG 1: Rang buoc CK_NguyenLieu_GiaNhap hoat dong dung ==';
    PRINT N'He thong tu choi luu, thong bao loi: ' + ERROR_MESSAGE();
END CATCH
GO

-- 2) MINH CHUNG STORED PROCEDURE + TRANSACTION ROLLBACK
--    Tao mot phieu xuat vuot qua ton kho hien co -> sp_XacNhanPhieuXuat
--    phai TU CHOI va KHONG duoc tru mot phan nao ca (all-or-nothing).

DECLARE @TonTruoc DECIMAL(18,2), @TonSau DECIMAL(18,2);

SELECT @TonTruoc = SoLuongTon FROM dbo.NguyenLieu WHERE MaNguyenLieu = N'NL0001'; -- Hoa cuc kho

INSERT INTO dbo.PhieuXuat (MaPhieu, NoiNhan, NguoiTaoID, TrangThai)
VALUES (N'PX_TEST_VUOTTON', N'Test rollback', 3, N'ChoXacNhan');

DECLARE @MaPhieuTestID INT = SCOPE_IDENTITY();

INSERT INTO dbo.ChiTietPhieuXuat (PhieuXuatID, NguyenLieuID, SoLuong, DonGia)
SELECT @MaPhieuTestID, NguyenLieuID, 999999, 0   -- so luong vo ly, chac chan vuot ton
FROM dbo.NguyenLieu WHERE MaNguyenLieu = N'NL0001';

BEGIN TRY
    EXEC dbo.sp_XacNhanPhieuXuat @PhieuXuatID = @MaPhieuTestID, @NguoiDungID = 3;
END TRY
BEGIN CATCH
    PRINT N'== MINH CHUNG 2: sp_XacNhanPhieuXuat tu choi xuat vuot ton (rollback) ==';
    PRINT N'Thong bao loi (dung nhu mong doi): ' + ERROR_MESSAGE();
END CATCH

SELECT @TonSau = SoLuongTon FROM dbo.NguyenLieu WHERE MaNguyenLieu = N'NL0001';

SELECT
    N'NL0001 - Hoa cuc kho' AS NguyenLieu,
    @TonTruoc AS TonKhoTruocKhiThu,
    @TonSau   AS TonKhoSauKhiThu,
    CASE WHEN @TonTruoc = @TonSau THEN N'DUNG: ton kho khong doi (rollback thanh cong)'
         ELSE N'SAI: ton kho da bi thay doi!' END AS KetLuan;
GO

-- 3) MINH CHUNG CAC VIEW CANH BAO (FR2 / FR7)

PRINT N'== MINH CHUNG 3a: Nguyen lieu duoi nguong ton kho toi thieu ==';
SELECT * FROM dbo.vw_NguyenLieuSapHet ORDER BY MaNguyenLieu;

PRINT N'== MINH CHUNG 3b: Nguyen lieu sap het han su dung (<=7 ngay) ==';
SELECT * FROM dbo.vw_NguyenLieuSapHetHan ORDER BY SoNgayConLai;
GO

-- 4) MINH CHUNG TRIGGER TU DONG CAP NHAT NgayCapNhat

SELECT MaNguyenLieu, TenNguyenLieu, SoLuongTon, NgayCapNhat
FROM dbo.NguyenLieu
WHERE MaNguyenLieu = N'NL0001';   -- NgayCapNhat phai co gia tri do da duoc sp_XacNhanPhieuNhap cap nhat truoc do

UPDATE dbo.NguyenLieu SET MoTa = N'Cap nhat thu de kiem tra trigger' WHERE MaNguyenLieu = N'NL0002';

PRINT N'== MINH CHUNG 4: Trigger TR_NguyenLieu_CapNhatThoiGian da tu dong ghi thoi diem sua doi ==';
SELECT MaNguyenLieu, TenNguyenLieu, MoTa, NgayCapNhat
FROM dbo.NguyenLieu
WHERE MaNguyenLieu = N'NL0002';
GO


-- 5) MINH CHUNG NHAT KY TRUY VET TON KHO (NhatKyTonKho)
-- Xem lai toan bo lich su thay doi ton kho da phat sinh tu cac buoc tren

PRINT N'== MINH CHUNG 5: Nhat ky thay doi ton kho (NhatKyTonKho) ==';
SELECT
    nk.NhatKyID, nl.MaNguyenLieu, nl.TenNguyenLieu,
    nk.LoaiThayDoi, nk.SoLuongThayDoi, nk.TonTruoc, nk.TonSau,
    nk.LoaiChungTu, nk.ChungTuID, nd.HoTen AS NguoiThucHien, nk.ThoiDiem
FROM dbo.NhatKyTonKho nk
INNER JOIN dbo.NguyenLieu nl ON nl.NguyenLieuID = nk.NguyenLieuID
LEFT JOIN dbo.NguoiDung nd ON nd.NguoiDungID = nk.NguoiThucHienID
ORDER BY nk.ThoiDiem;
GO

-- 6) MINH CHUNG KET QUA KIEM KE (PhieuKiemKe) - phat hien va xu ly chenh lech

PRINT N'== MINH CHUNG 6: Chi tiet phieu kiem ke va chenh lech da phat hien ==';
SELECT
    pk.MaPhieuKiemKe, nl.MaNguyenLieu, nl.TenNguyenLieu,
    ct.SoLuongHeThong, ct.SoLuongThucTe, ct.ChenhLech, ct.GhiChu
FROM dbo.ChiTietKiemKe ct
INNER JOIN dbo.PhieuKiemKe pk ON pk.PhieuKiemKeID = ct.PhieuKiemKeID
INNER JOIN dbo.NguyenLieu nl ON nl.NguyenLieuID = ct.NguyenLieuID
ORDER BY pk.MaPhieuKiemKe, nl.MaNguyenLieu;
GO

DELETE FROM dbo.ChiTietPhieuXuat WHERE PhieuXuatID IN (SELECT PhieuXuatID FROM dbo.PhieuXuat WHERE MaPhieu = N'PX_TEST_VUOTTON');
DELETE FROM dbo.PhieuXuat WHERE MaPhieu = N'PX_TEST_VUOTTON';
GO
