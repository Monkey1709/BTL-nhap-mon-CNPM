/*
Script Post-Deployment
-----------------------------------------------------------------------------
File nay chay TU DONG sau khi Publish project trong Visual Studio (SSDT).
No nap du lieu mau (DuLieuMau) theo dung thu tu phu thuoc khoa ngoai.

Neu ban KHONG dung Visual Studio Publish (chi chay QuanLyKho_Chazhidu_Full.sql
truc tiep trong SSMS), thi khong can quan tam file nay - du lieu mau da
duoc nap san trong QuanLyKho_Chazhidu_Full.sql roi.
-----------------------------------------------------------------------------
*/

:r .\..\DuLieuMau\01_NguoiDung.sql
:r .\..\DuLieuMau\02_DanhMuc.sql
:r .\..\DuLieuMau\03_NhaCungCap.sql
:r .\..\DuLieuMau\04_NguyenLieu.sql
:r .\..\DuLieuMau\05_PhieuNhap.sql
:r .\..\DuLieuMau\06_PhieuXuat.sql
:r .\..\DuLieuMau\07_PhieuKiemKe.sql
