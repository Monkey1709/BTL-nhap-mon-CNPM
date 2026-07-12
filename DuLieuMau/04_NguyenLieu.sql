-- 20 nguyen lieu voi cac trang thai khac nhau: binh thuong, duoi nguong toi thieu,
-- sap het han (<=7 ngay), da xoa mem (DaXoa=1) - dung de kiem thu cac VIEW canh bao.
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
