CREATE TABLE dbo.ChiTietKiemKe
(
    ChiTietKiemKeID  INT IDENTITY(1,1)  NOT NULL,
    PhieuKiemKeID    INT                NOT NULL,
    NguyenLieuID     INT                NOT NULL,
    SoLuongHeThong   DECIMAL(18,2)      NOT NULL,   -- so lieu tren he thong tai thoi diem kiem ke
    SoLuongThucTe    DECIMAL(18,2)      NOT NULL,   -- so lieu dem thuc te
    ChenhLech        AS (SoLuongThucTe - SoLuongHeThong) PERSISTED,
    GhiChu           NVARCHAR(255)      NULL,
    CONSTRAINT PK_ChiTietKiemKe PRIMARY KEY CLUSTERED (ChiTietKiemKeID),
    CONSTRAINT UQ_ChiTietKiemKe UNIQUE (PhieuKiemKeID, NguyenLieuID),
    CONSTRAINT FK_ChiTietKiemKe_Phieu FOREIGN KEY (PhieuKiemKeID) REFERENCES dbo.PhieuKiemKe(PhieuKiemKeID) ON DELETE CASCADE,
    CONSTRAINT FK_ChiTietKiemKe_NguyenLieu FOREIGN KEY (NguyenLieuID) REFERENCES dbo.NguyenLieu(NguyenLieuID)
);
GO
