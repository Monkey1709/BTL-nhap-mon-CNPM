-- Huy phieu xuat: neu phieu da tru ton kho (HoanTat) thi hoan tra lai so luong, ghi log dieu chinh.
CREATE OR ALTER PROCEDURE dbo.sp_HuyPhieuXuat
    @PhieuXuatID  INT,
    @NguoiDungID  INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @TrangThaiHienTai NVARCHAR(20);

        SELECT @TrangThaiHienTai = TrangThai
        FROM dbo.PhieuXuat WITH (UPDLOCK, ROWLOCK)
        WHERE PhieuXuatID = @PhieuXuatID;

        IF @TrangThaiHienTai IS NULL
            THROW 53000, N'Phieu xuat khong ton tai.', 1;

        IF @TrangThaiHienTai = N'DaHuy'
            THROW 53001, N'Phieu xuat da duoc huy truoc do.', 1;

        IF @TrangThaiHienTai IN (N'DaXacNhan', N'DangGiaoHang', N'HoanTat')
        BEGIN
            UPDATE nl
                SET nl.SoLuongTon = nl.SoLuongTon + ct.SoLuong
            FROM dbo.NguyenLieu nl
            INNER JOIN dbo.ChiTietPhieuXuat ct ON ct.NguyenLieuID = nl.NguyenLieuID
            WHERE ct.PhieuXuatID = @PhieuXuatID;

            INSERT INTO dbo.NhatKyTonKho (NguyenLieuID, LoaiThayDoi, SoLuongThayDoi, TonTruoc, TonSau, LoaiChungTu, ChungTuID, NguoiThucHienID)
            SELECT ct.NguyenLieuID, N'DieuChinh', ct.SoLuong, nl.SoLuongTon - ct.SoLuong, nl.SoLuongTon, N'HuyPhieuXuat', @PhieuXuatID, @NguoiDungID
            FROM dbo.ChiTietPhieuXuat ct
            INNER JOIN dbo.NguyenLieu nl ON nl.NguyenLieuID = ct.NguyenLieuID
            WHERE ct.PhieuXuatID = @PhieuXuatID;
        END

        UPDATE dbo.PhieuXuat
            SET TrangThai = N'DaHuy'
        WHERE PhieuXuatID = @PhieuXuatID;

        COMMIT TRANSACTION;
        SELECT N'Huy phieu xuat thanh cong.' AS ThongBao;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
