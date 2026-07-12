-- Bang tai khoan nguoi dung, phuc vu FR1 (Quan ly tai khoan nhan vien) va phan quyen 4 vai tro
CREATE TABLE dbo.NguoiDung
(
    NguoiDungID     INT IDENTITY(1,1)   NOT NULL,
    TenDangNhap     NVARCHAR(50)        NOT NULL,
    MatKhauMaHoa    VARBINARY(64)       NOT NULL,   -- luu hash (demo bang HASHBYTES); thuc te nen hash+salt o tang backend (bcrypt/argon2)
    HoTen           NVARCHAR(100)       NOT NULL,
    Email           NVARCHAR(100)       NULL,
    SoDienThoai     NVARCHAR(20)        NULL,
    VaiTro          NVARCHAR(20)        NOT NULL,   -- Admin | QuanLyKho | NhanVienKho | KeToan
    DangHoatDong    BIT                 NOT NULL CONSTRAINT DF_NguoiDung_DangHoatDong DEFAULT (1),
    NgayTao         DATETIME2           NOT NULL CONSTRAINT DF_NguoiDung_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat     DATETIME2           NULL,
    CONSTRAINT PK_NguoiDung PRIMARY KEY CLUSTERED (NguoiDungID),
    CONSTRAINT UQ_NguoiDung_TenDangNhap UNIQUE (TenDangNhap),
    CONSTRAINT CK_NguoiDung_VaiTro CHECK (VaiTro IN (N'Admin', N'QuanLyKho', N'NhanVienKho', N'KeToan'))
);
GO
