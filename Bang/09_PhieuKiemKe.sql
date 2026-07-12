-- Phieu kiem ke kho - BANG BI THIEU trong thiet ke CSDL truoc day du SRS/quy trinh nghiep vu
-- da mo ta ro (muc 3.6.4 SRS: "stock_checks so sanh ton kho thuc te voi he thong").
CREATE TABLE dbo.PhieuKiemKe
(
    PhieuKiemKeID    INT IDENTITY(1,1)  NOT NULL,
    MaPhieuKiemKe    NVARCHAR(20)       NOT NULL,
    NgayKiemKe       DATETIME2          NOT NULL CONSTRAINT DF_PhieuKiemKe_NgayKiemKe DEFAULT (SYSDATETIME()),
    NguoiTaoID       INT                NOT NULL,
    TrangThai        NVARCHAR(20)       NOT NULL CONSTRAINT DF_PhieuKiemKe_TrangThai DEFAULT (N'DangKiemKe'),
    GhiChu           NVARCHAR(255)      NULL,
    CONSTRAINT PK_PhieuKiemKe PRIMARY KEY CLUSTERED (PhieuKiemKeID),
    CONSTRAINT UQ_PhieuKiemKe_MaPhieu UNIQUE (MaPhieuKiemKe),
    CONSTRAINT FK_PhieuKiemKe_NguoiDung FOREIGN KEY (NguoiTaoID) REFERENCES dbo.NguoiDung(NguoiDungID),
    CONSTRAINT CK_PhieuKiemKe_TrangThai CHECK (TrangThai IN (N'DangKiemKe', N'HoanTat'))
);
GO
