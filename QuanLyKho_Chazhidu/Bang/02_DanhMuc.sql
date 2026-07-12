-- Danh muc nguyen lieu (tra hoa kho, tra thao moc, bao bi...)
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
