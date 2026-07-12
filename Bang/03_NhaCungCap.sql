-- Nha cung cap nguyen lieu tra hoa
CREATE TABLE dbo.NhaCungCap
(
    NhaCungCapID    INT IDENTITY(1,1)   NOT NULL,
    TenNhaCungCap   NVARCHAR(150)       NOT NULL,
    NguoiLienHe     NVARCHAR(100)       NULL,
    SoDienThoai     NVARCHAR(20)        NULL,
    Email           NVARCHAR(100)       NULL,
    DiaChi          NVARCHAR(255)       NULL,
    TrangThai       NVARCHAR(20)        NOT NULL CONSTRAINT DF_NhaCungCap_TrangThai DEFAULT (N'HoatDong'),
    NgayTao         DATETIME2           NOT NULL CONSTRAINT DF_NhaCungCap_NgayTao DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_NhaCungCap PRIMARY KEY CLUSTERED (NhaCungCapID),
    CONSTRAINT CK_NhaCungCap_TrangThai CHECK (TrangThai IN (N'HoatDong', N'NgungHopTac'))
);
GO
