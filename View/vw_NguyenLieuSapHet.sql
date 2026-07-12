-- Canh bao nguyen lieu duoi nguong ton kho toi thieu (FR2)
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
