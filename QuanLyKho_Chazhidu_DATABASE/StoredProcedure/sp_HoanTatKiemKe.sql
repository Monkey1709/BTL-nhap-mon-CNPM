-- Hoan tat kiem ke: dieu chinh ton kho theo so lieu thuc te (chi voi dong co chenh lech),
-- ghi log 'DieuChinh' de truy vet nguyen nhan dieu chinh.
CREATE PROCEDURE dbo.sp_HoanTatKiemKe
    @PhieuKiemKeID  INT,
    @NguoiDungID    INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.PhieuKiemKe WHERE PhieuKiemKeID = @PhieuKiemKeID)
            THROW 54000, N'Phieu kiem ke khong ton tai.', 1;

        IF EXISTS (SELECT 1 FROM dbo.PhieuKiemKe WHERE PhieuKiemKeID = @PhieuKiemKeID AND TrangThai = N'HoanTat')
            THROW 54001, N'Phieu kiem ke da hoan tat truoc do.', 1;

        UPDATE nl
            SET nl.SoLuongTon = ct.SoLuongThucTe
        FROM dbo.NguyenLieu nl
        INNER JOIN dbo.ChiTietKiemKe ct ON ct.NguyenLieuID = nl.NguyenLieuID
        WHERE ct.PhieuKiemKeID = @PhieuKiemKeID
          AND ct.SoLuongThucTe <> ct.SoLuongHeThong;

        INSERT INTO dbo.NhatKyTonKho (NguyenLieuID, LoaiThayDoi, SoLuongThayDoi, TonTruoc, TonSau, LoaiChungTu, ChungTuID, NguoiThucHienID)
        SELECT NguyenLieuID, N'DieuChinh', (SoLuongThucTe - SoLuongHeThong), SoLuongHeThong, SoLuongThucTe, N'PhieuKiemKe', @PhieuKiemKeID, @NguoiDungID
        FROM dbo.ChiTietKiemKe
        WHERE PhieuKiemKeID = @PhieuKiemKeID
          AND SoLuongThucTe <> SoLuongHeThong;

        UPDATE dbo.PhieuKiemKe
            SET TrangThai = N'HoanTat'
        WHERE PhieuKiemKeID = @PhieuKiemKeID;

        COMMIT TRANSACTION;
        SELECT N'Hoan tat kiem ke, da dieu chinh ton kho theo so lieu thuc te.' AS ThongBao;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
