-- Xac nhan nhap kho: cong ton kho cho tat ca dong trong phieu, ghi nhat ky, doi trang thai.
-- Toan bo thao tac nam trong 1 TRANSACTION - loi o buoc nao se ROLLBACK toan bo.
CREATE PROCEDURE dbo.sp_XacNhanPhieuNhap
    @PhieuNhapID  INT,
    @NguoiDungID  INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @TrangThaiHienTai NVARCHAR(20);

        SELECT @TrangThaiHienTai = TrangThai
        FROM dbo.PhieuNhap WITH (UPDLOCK, ROWLOCK)
        WHERE PhieuNhapID = @PhieuNhapID;

        IF @TrangThaiHienTai IS NULL
            THROW 51000, N'Phieu nhap khong ton tai.', 1;

        IF @TrangThaiHienTai = N'DaNhapKho'
            THROW 51001, N'Phieu nhap da duoc xac nhan truoc do.', 1;

        IF @TrangThaiHienTai = N'DaHuy'
            THROW 51002, N'Phieu nhap da bi huy, khong the xac nhan.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.ChiTietPhieuNhap WHERE PhieuNhapID = @PhieuNhapID)
            THROW 51003, N'Phieu nhap khong co nguyen lieu nao.', 1;

        -- Cong ton kho cho tung nguyen lieu trong phieu
        UPDATE nl
            SET nl.SoLuongTon = nl.SoLuongTon + ct.SoLuong
        FROM dbo.NguyenLieu nl
        INNER JOIN dbo.ChiTietPhieuNhap ct ON ct.NguyenLieuID = nl.NguyenLieuID
        WHERE ct.PhieuNhapID = @PhieuNhapID;

        -- Ghi nhat ky truy vet
        INSERT INTO dbo.NhatKyTonKho (NguyenLieuID, LoaiThayDoi, SoLuongThayDoi, TonTruoc, TonSau, LoaiChungTu, ChungTuID, NguoiThucHienID)
        SELECT ct.NguyenLieuID, N'NhapKho', ct.SoLuong, nl.SoLuongTon - ct.SoLuong, nl.SoLuongTon, N'PhieuNhap', @PhieuNhapID, @NguoiDungID
        FROM dbo.ChiTietPhieuNhap ct
        INNER JOIN dbo.NguyenLieu nl ON nl.NguyenLieuID = ct.NguyenLieuID
        WHERE ct.PhieuNhapID = @PhieuNhapID;

        UPDATE dbo.PhieuNhap
            SET TrangThai = N'DaNhapKho', NgayXacNhan = SYSDATETIME()
        WHERE PhieuNhapID = @PhieuNhapID;

        COMMIT TRANSACTION;
        SELECT N'Xac nhan nhap kho thanh cong.' AS ThongBao;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
