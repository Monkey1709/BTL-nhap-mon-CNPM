-- Nhat ky thay doi ton kho - dap ung yeu cau truy vet cua SRS (muc 3.6.6:
-- "Moi thay doi ve so luong ton kho can co log ghi nhan day du de truy vet").
CREATE TABLE dbo.NhatKyTonKho
(
    NhatKyID         BIGINT IDENTITY(1,1) NOT NULL,
    NguyenLieuID     INT                NOT NULL,
    LoaiThayDoi      NVARCHAR(20)       NOT NULL,   -- NhapKho | XuatKho | DieuChinh
    SoLuongThayDoi   DECIMAL(18,2)      NOT NULL,   -- + tang / - giam
    TonTruoc         DECIMAL(18,2)      NOT NULL,
    TonSau           DECIMAL(18,2)      NOT NULL,
    LoaiChungTu      NVARCHAR(30)       NULL,       -- PhieuNhap | PhieuXuat | PhieuKiemKe | HuyPhieuXuat
    ChungTuID        INT                NULL,
    NguoiThucHienID  INT                NULL,
    ThoiDiem         DATETIME2          NOT NULL CONSTRAINT DF_NhatKyTonKho_ThoiDiem DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_NhatKyTonKho PRIMARY KEY CLUSTERED (NhatKyID),
    CONSTRAINT FK_NhatKyTonKho_NguyenLieu FOREIGN KEY (NguyenLieuID) REFERENCES dbo.NguyenLieu(NguyenLieuID),
    CONSTRAINT FK_NhatKyTonKho_NguoiDung FOREIGN KEY (NguoiThucHienID) REFERENCES dbo.NguoiDung(NguoiDungID),
    CONSTRAINT CK_NhatKyTonKho_LoaiThayDoi CHECK (LoaiThayDoi IN (N'NhapKho', N'XuatKho', N'DieuChinh'))
);
GO

CREATE NONCLUSTERED INDEX IX_NhatKyTonKho_NguyenLieuID ON dbo.NhatKyTonKho(NguyenLieuID);
CREATE NONCLUSTERED INDEX IX_NhatKyTonKho_ThoiDiem ON dbo.NhatKyTonKho(ThoiDiem);
GO
