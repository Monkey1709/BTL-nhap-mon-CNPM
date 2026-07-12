-- Phieu nhap kho (FR3)
CREATE TABLE dbo.PhieuNhap
(
    PhieuNhapID      INT IDENTITY(1,1)  NOT NULL,
    MaPhieu          NVARCHAR(20)       NOT NULL,
    NhaCungCapID     INT                NOT NULL,
    NguoiTaoID       INT                NOT NULL,
    NgayNhap         DATETIME2          NOT NULL CONSTRAINT DF_PhieuNhap_NgayNhap DEFAULT (SYSDATETIME()),
    TongTien         DECIMAL(18,2)      NOT NULL CONSTRAINT DF_PhieuNhap_TongTien DEFAULT (0),
    TrangThai        NVARCHAR(20)       NOT NULL CONSTRAINT DF_PhieuNhap_TrangThai DEFAULT (N'ChoXacNhan'),
    GhiChu           NVARCHAR(255)      NULL,
    NgayTao          DATETIME2          NOT NULL CONSTRAINT DF_PhieuNhap_NgayTao DEFAULT (SYSDATETIME()),
    NgayXacNhan      DATETIME2          NULL,
    CONSTRAINT PK_PhieuNhap PRIMARY KEY CLUSTERED (PhieuNhapID),
    CONSTRAINT UQ_PhieuNhap_MaPhieu UNIQUE (MaPhieu),
    CONSTRAINT FK_PhieuNhap_NhaCungCap FOREIGN KEY (NhaCungCapID) REFERENCES dbo.NhaCungCap(NhaCungCapID),
    CONSTRAINT FK_PhieuNhap_NguoiDung FOREIGN KEY (NguoiTaoID) REFERENCES dbo.NguoiDung(NguoiDungID),
    CONSTRAINT CK_PhieuNhap_TrangThai CHECK (TrangThai IN (N'ChoXacNhan', N'DaXacNhan', N'DaNhapKho', N'DaHuy'))
);
GO
