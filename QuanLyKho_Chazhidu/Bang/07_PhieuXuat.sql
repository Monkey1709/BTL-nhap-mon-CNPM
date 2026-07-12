-- Phieu xuat kho (FR4)
CREATE TABLE dbo.PhieuXuat
(
    PhieuXuatID      INT IDENTITY(1,1)  NOT NULL,
    MaPhieu          NVARCHAR(20)       NOT NULL,
    NoiNhan          NVARCHAR(150)      NULL,   -- co so / chi nhanh nhan hang
    NguoiTaoID       INT                NOT NULL,
    NguoiDuyetID     INT                NULL,
    NgayXuat         DATETIME2          NOT NULL CONSTRAINT DF_PhieuXuat_NgayXuat DEFAULT (SYSDATETIME()),
    TongTien         DECIMAL(18,2)      NOT NULL CONSTRAINT DF_PhieuXuat_TongTien DEFAULT (0),
    TrangThai        NVARCHAR(20)       NOT NULL CONSTRAINT DF_PhieuXuat_TrangThai DEFAULT (N'ChoXacNhan'),
    GhiChu           NVARCHAR(255)      NULL,
    NgayTao          DATETIME2          NOT NULL CONSTRAINT DF_PhieuXuat_NgayTao DEFAULT (SYSDATETIME()),
    NgayXacNhan      DATETIME2          NULL,
    CONSTRAINT PK_PhieuXuat PRIMARY KEY CLUSTERED (PhieuXuatID),
    CONSTRAINT UQ_PhieuXuat_MaPhieu UNIQUE (MaPhieu),
    CONSTRAINT FK_PhieuXuat_NguoiTao FOREIGN KEY (NguoiTaoID) REFERENCES dbo.NguoiDung(NguoiDungID),
    CONSTRAINT FK_PhieuXuat_NguoiDuyet FOREIGN KEY (NguoiDuyetID) REFERENCES dbo.NguoiDung(NguoiDungID),
    CONSTRAINT CK_PhieuXuat_TrangThai CHECK (TrangThai IN (N'ChoXacNhan', N'DaXacNhan', N'DangGiaoHang', N'HoanTat', N'GiaoHangThatBai', N'DaHuy'))
);
GO
