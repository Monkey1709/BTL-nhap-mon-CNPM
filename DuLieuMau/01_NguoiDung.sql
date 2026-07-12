-- 4 tai khoan dai dien 4 vai tro (mat khau demo: "Password123!", hash bang SHA2_256 chi de minh hoa)
INSERT INTO dbo.NguoiDung (TenDangNhap, MatKhauMaHoa, HoTen, Email, SoDienThoai, VaiTro) VALUES
(N'admin01', HASHBYTES('SHA2_256', N'Password123!'), N'Tran Minh Thanh', N'admin01@chazhidu.vn', N'0900000001', N'Admin'),
(N'ql01',    HASHBYTES('SHA2_256', N'Password123!'), N'Duong Thuy Linh',  N'ql01@chazhidu.vn',    N'0900000002', N'QuanLyKho'),
(N'nv01',    HASHBYTES('SHA2_256', N'Password123!'), N'Nguyen Van Bach',  N'nv01@chazhidu.vn',    N'0900000003', N'NhanVienKho'),
(N'kt01',    HASHBYTES('SHA2_256', N'Password123!'), N'Nguyen Thi Lan Anh', N'kt01@chazhidu.vn',  N'0900000004', N'KeToan');
GO
