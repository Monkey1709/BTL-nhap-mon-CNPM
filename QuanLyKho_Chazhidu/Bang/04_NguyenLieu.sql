-- Nguyen lieu / hang hoa trong kho.
-- Bo sung so voi thiet ke cu: NhaCungCapID (FK), HanSuDung, va 4 truong nhiet do/do am
-- de dap ung yeu cau dac thu FR7 (bao quan tra hoa).
CREATE TABLE dbo.NguyenLieu
(
    NguyenLieuID     INT IDENTITY(1,1)  NOT NULL,
    MaNguyenLieu     NVARCHAR(20)       NOT NULL,
    TenNguyenLieu    NVARCHAR(150)      NOT NULL,
    DanhMucID        INT                NOT NULL,
    NhaCungCapID     INT                NULL,
    DonViTinh        NVARCHAR(20)       NOT NULL,
    GiaNhap          DECIMAL(18,2)      NOT NULL,
    SoLuongTon       DECIMAL(18,2)      NOT NULL CONSTRAINT DF_NguyenLieu_SoLuongTon DEFAULT (0),
    NguongToiThieu   DECIMAL(18,2)      NOT NULL CONSTRAINT DF_NguyenLieu_NguongToiThieu DEFAULT (0),
    HanSuDung        DATE               NULL,
    NhietDoToiThieu  DECIMAL(5,2)       NULL,   -- FR7: nguong nhiet do bao quan toi thieu (°C)
    NhietDoToiDa     DECIMAL(5,2)       NULL,   -- FR7: nguong nhiet do bao quan toi da (°C)
    DoAmToiThieu     DECIMAL(5,2)       NULL,   -- FR7: nguong do am bao quan toi thieu (%)
    DoAmToiDa        DECIMAL(5,2)       NULL,   -- FR7: nguong do am bao quan toi da (%)
    MoTa             NVARCHAR(255)      NULL,
    DangSuDung       BIT                NOT NULL CONSTRAINT DF_NguyenLieu_DangSuDung DEFAULT (1),
    DaXoa            BIT                NOT NULL CONSTRAINT DF_NguyenLieu_DaXoa DEFAULT (0),
    NgayTao          DATETIME2          NOT NULL CONSTRAINT DF_NguyenLieu_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat      DATETIME2          NULL,
    CONSTRAINT PK_NguyenLieu PRIMARY KEY CLUSTERED (NguyenLieuID),
    CONSTRAINT UQ_NguyenLieu_MaNguyenLieu UNIQUE (MaNguyenLieu),
    CONSTRAINT FK_NguyenLieu_DanhMuc FOREIGN KEY (DanhMucID) REFERENCES dbo.DanhMuc(DanhMucID),
    CONSTRAINT FK_NguyenLieu_NhaCungCap FOREIGN KEY (NhaCungCapID) REFERENCES dbo.NhaCungCap(NhaCungCapID),
    CONSTRAINT CK_NguyenLieu_GiaNhap CHECK (GiaNhap >= 0),
    CONSTRAINT CK_NguyenLieu_SoLuongTon CHECK (SoLuongTon >= 0),      -- chan ton kho am ngay tai tang du lieu
    CONSTRAINT CK_NguyenLieu_NguongToiThieu CHECK (NguongToiThieu >= 0),
    CONSTRAINT CK_NguyenLieu_NhietDo CHECK (NhietDoToiThieu IS NULL OR NhietDoToiDa IS NULL OR NhietDoToiThieu <= NhietDoToiDa),
    CONSTRAINT CK_NguyenLieu_DoAm CHECK (DoAmToiThieu IS NULL OR DoAmToiDa IS NULL OR DoAmToiThieu <= DoAmToiDa)
);
GO

CREATE NONCLUSTERED INDEX IX_NguyenLieu_DanhMucID ON dbo.NguyenLieu(DanhMucID);
CREATE NONCLUSTERED INDEX IX_NguyenLieu_NhaCungCapID ON dbo.NguyenLieu(NhaCungCapID);
CREATE NONCLUSTERED INDEX IX_NguyenLieu_HanSuDung ON dbo.NguyenLieu(HanSuDung) WHERE DaXoa = 0;
GO
