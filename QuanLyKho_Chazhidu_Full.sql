
IF DB_ID(N'QuanLyKho_Chazhidu') IS NULL
BEGIN
    CREATE DATABASE QuanLyKho_Chazhidu;
END
GO

USE QuanLyKho_Chazhidu;
GO


CREATE TABLE dbo.NguoiDung
(
    NguoiDungID     INT IDENTITY(1,1)   NOT NULL,
    TenDangNhap     NVARCHAR(50)        NOT NULL,
    MatKhauMaHoa    VARBINARY(64)       NOT NULL,   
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


CREATE TABLE dbo.DanhMuc
(
    DanhMucID       INT IDENTITY(1,1)   NOT NULL,
    TenDanhMuc      NVARCHAR(100)       NOT NULL,
    MoTa            NVARCHAR(255)       NULL,
    DangSuDung      BIT                 NOT NULL CONSTRAINT DF_DanhMuc_DangSuDung DEFAULT (1),
    CONSTRAINT PK_DanhMuc PRIMARY KEY CLUSTERED (DanhMucID),
    CONSTRAINT UQ_DanhMuc_TenDanhMuc UNIQUE (TenDanhMuc)
);
GO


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

CREATE TABLE dbo.ChiTietKiemKe
(
    ChiTietKiemKeID  INT IDENTITY(1,1)  NOT NULL,
    PhieuKiemKeID    INT                NOT NULL,
    NguyenLieuID     INT                NOT NULL,
    SoLuongHeThong   DECIMAL(18,2)      NOT NULL, 
    SoLuongThucTe    DECIMAL(18,2)      NOT NULL,   
    ChenhLech        AS (SoLuongThucTe - SoLuongHeThong) PERSISTED,
    GhiChu           NVARCHAR(255)      NULL,
    CONSTRAINT PK_ChiTietKiemKe PRIMARY KEY CLUSTERED (ChiTietKiemKeID),
    CONSTRAINT UQ_ChiTietKiemKe UNIQUE (PhieuKiemKeID, NguyenLieuID),
    CONSTRAINT FK_ChiTietKiemKe_Phieu FOREIGN KEY (PhieuKiemKeID) REFERENCES dbo.PhieuKiemKe(PhieuKiemKeID) ON DELETE CASCADE,
    CONSTRAINT FK_ChiTietKiemKe_NguyenLieu FOREIGN KEY (NguyenLieuID) REFERENCES dbo.NguyenLieu(NguyenLieuID)
);
GO

CREATE TABLE dbo.NhatKyTonKho
(
    NhatKyID         BIGINT IDENTITY(1,1) NOT NULL,
    NguyenLieuID     INT                NOT NULL,
    LoaiThayDoi      NVARCHAR(20)       NOT NULL,   -- NhapKho | XuatKho | DieuChinh
    SoLuongThayDoi   DECIMAL(18,2)      NOT NULL,   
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

CREATE TRIGGER dbo.TR_NguyenLieu_CapNhatThoiGian
ON dbo.NguyenLieu
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE nl
        SET NgayCapNhat = SYSDATETIME()
    FROM dbo.NguyenLieu nl
    INNER JOIN inserted i ON i.NguyenLieuID = nl.NguyenLieuID;
END
GO

CREATE VIEW dbo.vw_NguyenLieuSapHet
AS
SELECT
    nl.NguyenLieuID, nl.MaNguyenLieu, nl.TenNguyenLieu,
    nl.SoLuongTon, nl.NguongToiThieu, nl.DonViTinh,
    dm.TenDanhMuc, ncc.TenNhaCungCap
FROM dbo.NguyenLieu nl
INNER JOIN dbo.DanhMuc dm ON dm.DanhMucID = nl.DanhMucID
LEFT JOIN dbo.NhaCungCap ncc ON ncc.NhaCungCapID = nl.NhaCungCapID
WHERE nl.DaXoa = 0
  AND nl.SoLuongTon <= nl.NguongToiThieu;
GO


CREATE VIEW dbo.vw_NguyenLieuSapHetHan
AS
SELECT
    nl.NguyenLieuID, nl.MaNguyenLieu, nl.TenNguyenLieu,
    nl.HanSuDung, nl.SoLuongTon, nl.DonViTinh,
    DATEDIFF(DAY, CAST(SYSDATETIME() AS DATE), nl.HanSuDung) AS SoNgayConLai
FROM dbo.NguyenLieu nl
WHERE nl.DaXoa = 0
  AND nl.HanSuDung IS NOT NULL
  AND nl.HanSuDung <= DATEADD(DAY, 7, CAST(SYSDATETIME() AS DATE));
GO

CREATE PROCEDURE dbo.sp_XacNhanPhieuNhap
    @PhieuNhapID  INT,
    @NguoiDungID  INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @TrangThaiHienTai NVARCHAR(20);

        SELECT @TrangThaiHienTai = TrangThai
        FROM dbo.PhieuNhap WITH (UPDLOCK, ROWLOCK)
        WHERE PhieuNhapID = @PhieuNhapID;

        IF @TrangThaiHienTai IS NULL
            THROW 51000, N'Phieu nhap khong ton tai.', 1;

        IF @TrangThaiHienTai = N'DaNhapKho'
            THROW 51001, N'Phieu nhap da duoc xac nhan truoc do.', 1;

        IF @TrangThaiHienTai = N'DaHuy'
            THROW 51002, N'Phieu nhap da bi huy, khong the xac nhan.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.ChiTietPhieuNhap WHERE PhieuNhapID = @PhieuNhapID)
            THROW 51003, N'Phieu nhap khong co nguyen lieu nao.', 1;

       
        UPDATE nl
            SET nl.SoLuongTon = nl.SoLuongTon + ct.SoLuong
        FROM dbo.NguyenLieu nl
        INNER JOIN dbo.ChiTietPhieuNhap ct ON ct.NguyenLieuID = nl.NguyenLieuID
        WHERE ct.PhieuNhapID = @PhieuNhapID;

   
        INSERT INTO dbo.NhatKyTonKho (NguyenLieuID, LoaiThayDoi, SoLuongThayDoi, TonTruoc, TonSau, LoaiChungTu, ChungTuID, NguoiThucHienID)
        SELECT ct.NguyenLieuID, N'NhapKho', ct.SoLuong, nl.SoLuongTon - ct.SoLuong, nl.SoLuongTon, N'PhieuNhap', @PhieuNhapID, @NguoiDungID
        FROM dbo.ChiTietPhieuNhap ct
        INNER JOIN dbo.NguyenLieu nl ON nl.NguyenLieuID = ct.NguyenLieuID
        WHERE ct.PhieuNhapID = @PhieuNhapID;

        UPDATE dbo.PhieuNhap
            SET TrangThai = N'DaNhapKho', NgayXacNhan = SYSDATETIME()
        WHERE PhieuNhapID = @PhieuNhapID;

        COMMIT TRANSACTION;
        SELECT N'Xac nhan nhap kho thanh cong.' AS ThongBao;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_XacNhanPhieuXuat
    @PhieuXuatID  INT,
    @NguoiDungID  INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @TrangThaiHienTai NVARCHAR(20);

        SELECT @TrangThaiHienTai = TrangThai
        FROM dbo.PhieuXuat WITH (UPDLOCK, ROWLOCK)
        WHERE PhieuXuatID = @PhieuXuatID;

        IF @TrangThaiHienTai IS NULL
            THROW 52000, N'Phieu xuat khong ton tai.', 1;

        IF @TrangThaiHienTai <> N'ChoXacNhan'
            THROW 52001, N'Phieu xuat khong o trang thai cho xac nhan.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.ChiTietPhieuXuat WHERE PhieuXuatID = @PhieuXuatID)
            THROW 52002, N'Phieu xuat khong co nguyen lieu nao.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.ChiTietPhieuXuat ct
            INNER JOIN dbo.NguyenLieu nl WITH (UPDLOCK, ROWLOCK) ON nl.NguyenLieuID = ct.NguyenLieuID
            WHERE ct.PhieuXuatID = @PhieuXuatID
              AND nl.SoLuongTon < ct.SoLuong
        )
            THROW 52003, N'So luong ton kho khong du de xuat cho mot hoac nhieu nguyen lieu.', 1;

        UPDATE nl
            SET nl.SoLuongTon = nl.SoLuongTon - ct.SoLuong
        FROM dbo.NguyenLieu nl
        INNER JOIN dbo.ChiTietPhieuXuat ct ON ct.NguyenLieuID = nl.NguyenLieuID
        WHERE ct.PhieuXuatID = @PhieuXuatID;

        INSERT INTO dbo.NhatKyTonKho (NguyenLieuID, LoaiThayDoi, SoLuongThayDoi, TonTruoc, TonSau, LoaiChungTu, ChungTuID, NguoiThucHienID)
        SELECT ct.NguyenLieuID, N'XuatKho', -ct.SoLuong, nl.SoLuongTon + ct.SoLuong, nl.SoLuongTon, N'PhieuXuat', @PhieuXuatID, @NguoiDungID
        FROM dbo.ChiTietPhieuXuat ct
        INNER JOIN dbo.NguyenLieu nl ON nl.NguyenLieuID = ct.NguyenLieuID
        WHERE ct.PhieuXuatID = @PhieuXuatID;

        UPDATE dbo.PhieuXuat
            SET TrangThai = N'DaXacNhan', NgayXacNhan = SYSDATETIME(), NguoiDuyetID = @NguoiDungID
        WHERE PhieuXuatID = @PhieuXuatID;

        COMMIT TRANSACTION;
        SELECT N'Xac nhan xuat kho thanh cong.' AS ThongBao;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_HuyPhieuXuat
    @PhieuXuatID  INT,
    @NguoiDungID  INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @TrangThaiHienTai NVARCHAR(20);

        SELECT @TrangThaiHienTai = TrangThai
        FROM dbo.PhieuXuat WITH (UPDLOCK, ROWLOCK)
        WHERE PhieuXuatID = @PhieuXuatID;

        IF @TrangThaiHienTai IS NULL
            THROW 53000, N'Phieu xuat khong ton tai.', 1;

        IF @TrangThaiHienTai = N'DaHuy'
            THROW 53001, N'Phieu xuat da duoc huy truoc do.', 1;

        IF @TrangThaiHienTai IN (N'DaXacNhan', N'DangGiaoHang', N'HoanTat')
        BEGIN
            UPDATE nl
                SET nl.SoLuongTon = nl.SoLuongTon + ct.SoLuong
            FROM dbo.NguyenLieu nl
            INNER JOIN dbo.ChiTietPhieuXuat ct ON ct.NguyenLieuID = nl.NguyenLieuID
            WHERE ct.PhieuXuatID = @PhieuXuatID;

            INSERT INTO dbo.NhatKyTonKho (NguyenLieuID, LoaiThayDoi, SoLuongThayDoi, TonTruoc, TonSau, LoaiChungTu, ChungTuID, NguoiThucHienID)
            SELECT ct.NguyenLieuID, N'DieuChinh', ct.SoLuong, nl.SoLuongTon - ct.SoLuong, nl.SoLuongTon, N'HuyPhieuXuat', @PhieuXuatID, @NguoiDungID
            FROM dbo.ChiTietPhieuXuat ct
            INNER JOIN dbo.NguyenLieu nl ON nl.NguyenLieuID = ct.NguyenLieuID
            WHERE ct.PhieuXuatID = @PhieuXuatID;
        END

        UPDATE dbo.PhieuXuat
            SET TrangThai = N'DaHuy'
        WHERE PhieuXuatID = @PhieuXuatID;

        COMMIT TRANSACTION;
        SELECT N'Huy phieu xuat thanh cong.' AS ThongBao;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE dbo.sp_HoanTatKiemKe
    @PhieuKiemKeID  INT,
    @NguoiDungID    INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.PhieuKiemKe WHERE PhieuKiemKeID = @PhieuKiemKeID)
            THROW 54000, N'Phieu kiem ke khong ton tai.', 1;

        IF EXISTS (SELECT 1 FROM dbo.PhieuKiemKe WHERE PhieuKiemKeID = @PhieuKiemKeID AND TrangThai = N'HoanTat')
            THROW 54001, N'Phieu kiem ke da hoan tat truoc do.', 1;

        UPDATE nl
            SET nl.SoLuongTon = ct.SoLuongThucTe
        FROM dbo.NguyenLieu nl
        INNER JOIN dbo.ChiTietKiemKe ct ON ct.NguyenLieuID = nl.NguyenLieuID
        WHERE ct.PhieuKiemKeID = @PhieuKiemKeID
          AND ct.SoLuongThucTe <> ct.SoLuongHeThong;

        INSERT INTO dbo.NhatKyTonKho (NguyenLieuID, LoaiThayDoi, SoLuongThayDoi, TonTruoc, TonSau, LoaiChungTu, ChungTuID, NguoiThucHienID)
        SELECT NguyenLieuID, N'DieuChinh', (SoLuongThucTe - SoLuongHeThong), SoLuongHeThong, SoLuongThucTe, N'PhieuKiemKe', @PhieuKiemKeID, @NguoiDungID
        FROM dbo.ChiTietKiemKe
        WHERE PhieuKiemKeID = @PhieuKiemKeID
          AND SoLuongThucTe <> SoLuongHeThong;

        UPDATE dbo.PhieuKiemKe
            SET TrangThai = N'HoanTat'
        WHERE PhieuKiemKeID = @PhieuKiemKeID;

        COMMIT TRANSACTION;
        SELECT N'Hoan tat kiem ke, da dieu chinh ton kho theo so lieu thuc te.' AS ThongBao;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


INSERT INTO dbo.NguoiDung (TenDangNhap, MatKhauMaHoa, HoTen, Email, SoDienThoai, VaiTro) VALUES
(N'admin01', HASHBYTES('SHA2_256', N'Password123!'), N'Tran Minh Thanh', N'admin01@chazhidu.vn', N'0900000001', N'Admin'),
(N'ql01',    HASHBYTES('SHA2_256', N'Password123!'), N'Duong Thuy Linh',  N'ql01@chazhidu.vn',    N'0900000002', N'QuanLyKho'),
(N'nv01',    HASHBYTES('SHA2_256', N'Password123!'), N'Nguyen Van Bach',  N'nv01@chazhidu.vn',    N'0900000003', N'NhanVienKho'),
(N'kt01',    HASHBYTES('SHA2_256', N'Password123!'), N'Nguyen Thi Lan Anh', N'kt01@chazhidu.vn',  N'0900000004', N'KeToan');
GO
Select * from dbo.NguoiDung ;

INSERT INTO dbo.DanhMuc (TenDanhMuc, MoTa) VALUES
(N'Tra hoa kho', N'Cac loai hoa kho dung pha tra: cuc, hong, nhai...'),
(N'Tra thao moc', N'La kho, re kho dung phoi hop pha che'),
(N'Siro va mut', N'Siro trai cay, mut duong dung pha che'),
(N'Topping', N'Tran chau, thach, pudding...'),
(N'Bao bi dong goi', N'Ly, ong hut, tui, nhan mac');
GO

INSERT INTO dbo.NhaCungCap (TenNhaCungCap, NguoiLienHe, SoDienThoai, Email, DiaChi, TrangThai) VALUES
(N'Cong ty Tra hoa Song Hong', N'Le Van A', N'0911111111', N'contact@songhongtea.vn', N'Ha Noi', N'HoatDong'),
(N'HTX Duoc lieu Tam Dao', N'Pham Thi B', N'0911111112', N'sales@tamdaoherb.vn', N'Vinh Phuc', N'HoatDong'),
(N'Cong ty Bao bi Xanh', N'Hoang Van C', N'0911111113', N'info@baobixanh.vn', N'Ha Noi', N'HoatDong'),
(N'Cong ty Siro Viet', N'Ngo Thi D', N'0911111114', N'contact@siroviet.vn', N'Bac Ninh', N'HoatDong'),
(N'Nha cung cap ngung hop tac', N'Vu Van E', N'0911111115', N'old@supplier.vn', N'Hai Phong', N'NgungHopTac');
GO

INSERT INTO dbo.NguyenLieu
    (MaNguyenLieu, TenNguyenLieu, DanhMucID, NhaCungCapID, DonViTinh, GiaNhap, SoLuongTon, NguongToiThieu, HanSuDung, NhietDoToiThieu, NhietDoToiDa, DoAmToiThieu, DoAmToiDa, DaXoa) VALUES
(N'NL0001', N'Hoa cuc kho', 1, 1, N'kg', 250000, 20, 5, DATEADD(DAY, 180, CAST(SYSDATETIME() AS DATE)), 15, 25, 40, 60, 0),
(N'NL0002', N'Hoa hong kho', 1, 1, N'kg', 320000, 3, 5, DATEADD(DAY, 200, CAST(SYSDATETIME() AS DATE)), 15, 25, 40, 60, 0),   -- duoi nguong toi thieu
(N'NL0003', N'Hoa nhai kho', 1, 1, N'kg', 280000, 15, 4, DATEADD(DAY, 3, CAST(SYSDATETIME() AS DATE)), 15, 25, 40, 60, 0),   -- sap het han (3 ngay)
(N'NL0004', N'Hoa dau bien kho', 1, 2, N'kg', 300000, 12, 4, DATEADD(DAY, 150, CAST(SYSDATETIME() AS DATE)), 15, 25, 40, 60, 0),
(N'NL0005', N'Hoa oai huong kho', 1, 2, N'kg', 350000, 8, 5, DATEADD(DAY, 120, CAST(SYSDATETIME() AS DATE)), 15, 25, 40, 60, 0),
(N'NL0006', N'La bac ha kho', 2, 2, N'kg', 180000, 25, 5, DATEADD(DAY, 100, CAST(SYSDATETIME() AS DATE)), 18, 25, 45, 65, 0),
(N'NL0007', N'Re cam thao kho', 2, 2, N'kg', 150000, 18, 5, DATEADD(DAY, 250, CAST(SYSDATETIME() AS DATE)), 18, 25, 45, 65, 0),
(N'NL0008', N'La sen kho', 2, 1, N'kg', 160000, 2, 5, DATEADD(DAY, 90, CAST(SYSDATETIME() AS DATE)), 18, 25, 45, 65, 0),      -- duoi nguong toi thieu
(N'NL0009', N'Tra xanh kho', 2, 1, N'kg', 220000, 30, 6, DATEADD(DAY, 200, CAST(SYSDATETIME() AS DATE)), 15, 22, 40, 55, 0),
(N'NL0010', N'Siro dao', 3, 4, N'lit', 90000, 40, 10, DATEADD(DAY, 365, CAST(SYSDATETIME() AS DATE)), NULL, NULL, NULL, NULL, 0),
(N'NL0011', N'Siro vai', 3, 4, N'lit', 95000, 5, 10, DATEADD(DAY, 300, CAST(SYSDATETIME() AS DATE)), NULL, NULL, NULL, NULL, 0), -- duoi nguong toi thieu
(N'NL0012', N'Mut tac', 3, 4, N'kg', 70000, 22, 8, DATEADD(DAY, 5, CAST(SYSDATETIME() AS DATE)), NULL, NULL, NULL, NULL, 0),     -- sap het han (5 ngay)
(N'NL0013', N'Siro duong mia', 3, 4, N'lit', 60000, 50, 10, DATEADD(DAY, 400, CAST(SYSDATETIME() AS DATE)), NULL, NULL, NULL, NULL, 0),
(N'NL0014', N'Tran chau den', 4, 3, N'kg', 45000, 35, 10, DATEADD(DAY, 60, CAST(SYSDATETIME() AS DATE)), 2, 10, NULL, NULL, 0),
(N'NL0015', N'Thach dua', 4, 3, N'kg', 40000, 28, 10, DATEADD(DAY, 45, CAST(SYSDATETIME() AS DATE)), 2, 10, NULL, NULL, 0),
(N'NL0016', N'Pudding trung', 4, 3, N'kg', 55000, 4, 8, DATEADD(DAY, 20, CAST(SYSDATETIME() AS DATE)), 2, 10, NULL, NULL, 0), -- duoi nguong toi thieu
(N'NL0017', N'Ly nhua 500ml', 5, 3, N'cai', 1200, 2000, 300, NULL, NULL, NULL, NULL, NULL, 0),
(N'NL0018', N'Ong hut giay', 5, 3, N'cai', 300, 5000, 500, NULL, NULL, NULL, NULL, NULL, 0),
(N'NL0019', N'Tui giay dung ly', 5, 3, N'cai', 500, 1500, 300, NULL, NULL, NULL, NULL, NULL, 0),
(N'NL0020', N'Hoa cuc kho (ngung dung)', 1, 5, N'kg', 250000, 0, 5, DATEADD(DAY, -10, CAST(SYSDATETIME() AS DATE)), 15, 25, 40, 60, 1); -- da xoa mem, da het han
GO
Select * from dbo.NguyenLieu ;

INSERT INTO dbo.PhieuNhap (MaPhieu, NhaCungCapID, NguoiTaoID, TrangThai) VALUES
(N'PN0001', 1, 3, N'ChoXacNhan'),
(N'PN0002', 2, 3, N'ChoXacNhan');
GO

INSERT INTO dbo.ChiTietPhieuNhap (PhieuNhapID, NguyenLieuID, SoLuong, DonGiaNhap) VALUES
(1, 1, 10, 245000),
(1, 2, 5,  318000),
(2, 6, 8,  178000),
(2, 7, 6,  148000);
GO


EXEC dbo.sp_XacNhanPhieuNhap @PhieuNhapID = 1, @NguoiDungID = 2;
GO


INSERT INTO dbo.PhieuXuat (MaPhieu, NoiNhan, NguoiTaoID, TrangThai) VALUES
(N'PX0001', N'Chi nhanh Cau Giay', 3, N'ChoXacNhan'),
(N'PX0002', N'Chi nhanh Thanh Xuan', 3, N'ChoXacNhan');
GO

INSERT INTO dbo.ChiTietPhieuXuat (PhieuXuatID, NguyenLieuID, SoLuong, DonGia) VALUES
(1, 9, 5, 260000),
(1, 14, 10, 55000),
(2, 17, 100, 1500);
GO

EXEC dbo.sp_XacNhanPhieuXuat @PhieuXuatID = 1, @NguoiDungID = 2;
GO

INSERT INTO dbo.PhieuKiemKe (MaPhieuKiemKe, NguoiTaoID, TrangThai, GhiChu) VALUES
(N'KK0001', 4, N'DangKiemKe', N'Kiem ke dinh ky thang');
GO

INSERT INTO dbo.ChiTietKiemKe (PhieuKiemKeID, NguyenLieuID, SoLuongHeThong, SoLuongThucTe, GhiChu)
SELECT 1, NguyenLieuID, SoLuongTon, SoLuongTon, NULL FROM dbo.NguyenLieu WHERE NguyenLieuID IN (9, 14, 17);
GO

UPDATE dbo.ChiTietKiemKe SET SoLuongThucTe = 23, GhiChu = N'Hao hut do dong goi' WHERE PhieuKiemKeID = 1 AND NguyenLieuID = 9;
GO


EXEC dbo.sp_HoanTatKiemKe @PhieuKiemKeID = 1, @NguoiDungID = 4;
GO
