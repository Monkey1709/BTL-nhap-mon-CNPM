CREATE TABLE dbo.ChiTietPhieuXuat
(
    ChiTietPhieuXuatID INT IDENTITY(1,1) NOT NULL,
    PhieuXuatID      INT                NOT NULL,
    NguyenLieuID     INT                NOT NULL,
    SoLuong          DECIMAL(18,2)      NOT NULL,
    DonGia           DECIMAL(18,2)      NOT NULL CONSTRAINT DF_ChiTietPhieuXuat_DonGia DEFAULT (0),
    CONSTRAINT PK_ChiTietPhieuXuat PRIMARY KEY CLUSTERED (ChiTietPhieuXuatID),
    CONSTRAINT UQ_ChiTietPhieuXuat UNIQUE (PhieuXuatID, NguyenLieuID),
    CONSTRAINT FK_ChiTietPhieuXuat_Phieu FOREIGN KEY (PhieuXuatID) REFERENCES dbo.PhieuXuat(PhieuXuatID) ON DELETE CASCADE,
    CONSTRAINT FK_ChiTietPhieuXuat_NguyenLieu FOREIGN KEY (NguyenLieuID) REFERENCES dbo.NguyenLieu(NguyenLieuID),
    CONSTRAINT CK_ChiTietPhieuXuat_SoLuong CHECK (SoLuong > 0)
);
GO

CREATE NONCLUSTERED INDEX IX_ChiTietPhieuXuat_NguyenLieuID ON dbo.ChiTietPhieuXuat(NguyenLieuID);
GO
