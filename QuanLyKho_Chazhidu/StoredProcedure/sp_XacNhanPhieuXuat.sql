-- Xac nhan xuat kho: kiem tra ton kho DU cho TAT CA dong truoc, chi tru khi chac chan du (all-or-nothing).
-- Neu bat ky dong nao khong du ton -> THROW -> ROLLBACK toan bo, khong tru mot phan.
CREATE PROCEDURE dbo.sp_XacNhanPhieuXuat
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
            THROW 52000, N'Phieu xuat khong ton tai.', 1;

        IF @TrangThaiHienTai IN (N'HoanTat', N'DaHuy')
            THROW 52001, N'Phieu xuat da hoan tat hoac da huy, khong the xac nhan lai.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.ChiTietPhieuXuat WHERE PhieuXuatID = @PhieuXuatID)
            THROW 52002, N'Phieu xuat khong co nguyen lieu nao.', 1;

        -- Kiem tra ton kho du cho TAT CA dong truoc khi tru (khoa dong de tranh doc song song ghi de)
        IF EXISTS (
            SELECT 1
            FROM dbo.ChiTietPhieuXuat ct
            INNER JOIN dbo.NguyenLieu nl WITH (UPDLOCK, ROWLOCK) ON nl.NguyenLieuID = ct.NguyenLieuID
            WHERE ct.PhieuXuatID = @PhieuXuatID
              AND nl.SoLuongTon < ct.SoLuong
        )
            THROW 52003, N'So luong ton kho khong du de xuat cho mot hoac nhieu nguyen lieu.', 1;

        UPDATE nl
            SET nl.SoLuongTon = nl.SoLuongTon - ct.SoLuong
        FROM dbo.NguyenLieu nl
        INNER JOIN dbo.ChiTietPhieuXuat ct ON ct.NguyenLieuID = nl.NguyenLieuID
        WHERE ct.PhieuXuatID = @PhieuXuatID;

        INSERT INTO dbo.NhatKyTonKho (NguyenLieuID, LoaiThayDoi, SoLuongThayDoi, TonTruoc, TonSau, LoaiChungTu, ChungTuID, NguoiThucHienID)
        SELECT ct.NguyenLieuID, N'XuatKho', -ct.SoLuong, nl.SoLuongTon + ct.SoLuong, nl.SoLuongTon, N'PhieuXuat', @PhieuXuatID, @NguoiDungID
        FROM dbo.ChiTietPhieuXuat ct
        INNER JOIN dbo.NguyenLieu nl ON nl.NguyenLieuID = ct.NguyenLieuID
        WHERE ct.PhieuXuatID = @PhieuXuatID;

        UPDATE dbo.PhieuXuat
            SET TrangThai = N'HoanTat', NgayXacNhan = SYSDATETIME(), NguoiDuyetID = @NguoiDungID
        WHERE PhieuXuatID = @PhieuXuatID;

        COMMIT TRANSACTION;
        SELECT N'Xac nhan xuat kho thanh cong.' AS ThongBao;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
