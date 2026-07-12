CREATE TABLE dbo.ChiTietPhieuNhap
(
    ChiTietPhieuNhapID INT IDENTITY(1,1) NOT NULL,
    PhieuNhapID      INT                NOT NULL,
    NguyenLieuID     INT                NOT NULL,
    SoLuong          DECIMAL(18,2)      NOT NULL,
    DonGiaNhap       DECIMAL(18,2)      NOT NULL,
    CONSTRAINT PK_ChiTietPhieuNhap PRIMARY KEY CLUSTERED (ChiTietPhieuNhapID),
    CONSTRAINT UQ_ChiTietPhieuNhap UNIQUE (PhieuNhapID, NguyenLieuID),
    CONSTRAINT FK_ChiTietPhieuNhap_Phieu FOREIGN KEY (PhieuNhapID) REFERENCES dbo.PhieuNhap(PhieuNhapID) ON DELETE CASCADE,
    CONSTRAINT FK_ChiTietPhieuNhap_NguyenLieu FOREIGN KEY (NguyenLieuID) REFERENCES dbo.NguyenLieu(NguyenLieuID),
    CONSTRAINT CK_ChiTietPhieuNhap_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_ChiTietPhieuNhap_DonGia CHECK (DonGiaNhap >= 0)
);
GO

CREATE NONCLUSTERED INDEX IX_ChiTietPhieuNhap_NguyenLieuID ON dbo.ChiTietPhieuNhap(NguyenLieuID);
GO
