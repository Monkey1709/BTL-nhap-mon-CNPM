-- Trigger: tu dong cap nhat NgayCapNhat moi khi NguyenLieu thay doi,
-- tach rieng phan "ghi nhan thoi diem sua doi" khoi logic nghiep vu trong Stored Procedure.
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
