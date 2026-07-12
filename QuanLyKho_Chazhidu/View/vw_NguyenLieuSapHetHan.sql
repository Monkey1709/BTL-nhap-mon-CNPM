-- Canh bao nguyen lieu sap het han su dung trong vong 7 ngay (dac thu tra hoa - FR2/FR7)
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
