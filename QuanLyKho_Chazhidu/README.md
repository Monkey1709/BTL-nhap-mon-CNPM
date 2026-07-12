# CSDL Quan ly kho Chazhidu — Huong dan su dung (nhiem vu Database)

Toan bo ten bang, ten cot, ten Stored Procedure, View, Trigger da duoc **Viet hoa**
(khong dau, dung quy uoc dat ten CSDL tieng Viet pho bien) de de doi chieu voi
cac tai lieu SRS/dac ta nghiep vu ban da lam truoc do.

## 1. Noi dung goi nay

```
QuanLyKho_Chazhidu/
├── QuanLyKho_Chazhidu.sqlproj     <- mo truc tiep bang Visual Studio (SQL Server Database Project)
├── QuanLyKho_Chazhidu_Full.sql    <- BAN GOP 1 FILE DUY NHAT: chay trong SSMS hoac VS Query Window
├── MinhChung.sql                  <- script chay SAU khi co du lieu, dung de chup anh minh chung
├── Scripts/
│   ├── 01_TaoCoSoDuLieu.sql
│   └── Script.PostDeployment.sql  <- tu dong nap du lieu mau khi Publish tu Visual Studio
├── Bang/                          <- 11 bang, moi bang 1 file
├── View/                          <- 2 view canh bao (ton thap / sap het han)
├── Trigger/                       <- 1 trigger tu dong cap nhat NgayCapNhat
├── StoredProcedure/                <- 4 stored procedure xu ly nghiep vu loi
└── DuLieuMau/                     <- du lieu mau (7 file, chay theo thu tu 01→07)
```

## 2. Bang doi chieu ten (tieng Anh cu -> tieng Viet moi)

| Truoc (Eng) | Sau (Vietnamese) |
|---|---|
| Database `ChazhiduWMS` | `QuanLyKho_Chazhidu` |
| `Users` | `NguoiDung` |
| `Category` | `DanhMuc` |
| `Supplier` | `NhaCungCap` |
| `Ingredient` | `NguyenLieu` |
| `ImportReceipt` / `ImportReceiptDetail` | `PhieuNhap` / `ChiTietPhieuNhap` |
| `ExportReceipt` / `ExportReceiptDetail` | `PhieuXuat` / `ChiTietPhieuXuat` |
| `StockCheck` / `StockCheckDetail` | `PhieuKiemKe` / `ChiTietKiemKe` |
| `StockLog` | `NhatKyTonKho` |
| `vw_LowStockIngredients` | `vw_NguyenLieuSapHet` |
| `vw_ExpiringIngredients` | `vw_NguyenLieuSapHetHan` |
| `TR_Ingredient_SetUpdatedAt` | `TR_NguyenLieu_CapNhatThoiGian` |
| `sp_ConfirmImportReceipt` | `sp_XacNhanPhieuNhap` |
| `sp_ConfirmExportReceipt` | `sp_XacNhanPhieuXuat` |
| `sp_CancelExportReceipt` | `sp_HuyPhieuXuat` |
| `sp_CompleteStockCheck` | `sp_HoanTatKiemKe` |

Cac gia tri enum trong cot `TrangThai`/`VaiTro`/`LoaiThayDoi` giu nguyen dang
tieng Viet khong dau (vi du `ChoXacNhan`, `DaNhapKho`, `QuanLyKho`, `NhapKho`...)
vi day la gia tri du lieu (code), khong phai ten doi tuong CSDL, nen giu ngan
gon de code ung dung (Backend) so sanh chuoi de dang, khong bi loi encoding.

## 3. Hai cach chay

### Cach A — Nhanh nhat, chac chan chay duoc: SSMS / VS Query Window
1. Mo **SQL Server Management Studio** hoac trong **Visual Studio** vao `View > SQL Server Object Explorer` → chuot phai vao server → **New Query**.
2. Mo file `QuanLyKho_Chazhidu_Full.sql`, nhan **Execute** toan bo (F5).
3. File nay tu tao database `QuanLyKho_Chazhidu`, tao toan bo bang/rang buoc/view/trigger/stored procedure, va **nap san du lieu mau** (bao gom goi thu cac stored procedure de ton kho duoc cap nhat ngay).
4. Sau do mo `MinhChung.sql`, chay de lay cac ket qua dung chup anh minh chung (xem muc 5).

### Cach B — Dung chuan "Visual Studio Database Project" (SSDT)
1. Mo Visual Studio → **File > Open > Project/Solution** → chon `QuanLyKho_Chazhidu.sqlproj`.
   - *Neu VS bao loi khong load duoc project* (do phien ban SSDT khac may minh dung de soan): tao moi **File > New > Project > SQL Server Database Project**, dat ten `QuanLyKho_Chazhidu`, sau do chuot phai vao project → **Add > Existing Item** → chon toan bo cac file/folder trong `Bang/`, `View/`, `Trigger/`, `StoredProcedure/`. Cach nay luon chay duoc bat ke phien ban SSDT.
2. Chuot phai vao project → **Publish**. Chon ket noi toi LocalDB hoac SQL Server instance cua ban, dat ten database `QuanLyKho_Chazhidu` → **Publish**.
3. Visual Studio se tu build toan bo schema, sau do tu chay `Scripts/Script.PostDeployment.sql` de nap du lieu mau.
4. Vao SQL Server Object Explorer de xem cay database vua tao — day la anh chup "minh chung" truc quan nhat cho thay.

## 4. Vi sao thiet ke lai so voi ban `Thiet ke CSDL` cu

| Van de trong thiet ke cu | Da sua trong ban nay |
|---|---|
| Bang `ingredient` thieu `supplierID`, khong noi duoc voi bang `supplier` du SRS yeu cau | Them `NhaCungCapID` (FK) vao `NguyenLieu` |
| Thieu truong han su dung du SRS ghi ro day la du lieu bat buoc | Them `HanSuDung` |
| Thieu hoan toan yeu cau FR7 (giam sat nhiet do/do am — dac thu tra hoa) | Them `NhietDoToiThieu/NhietDoToiDa/DoAmToiThieu/DoAmToiDa` + CHECK constraint hop le khoang gia tri |
| SRS mo ta bang `stock_checks` (kiem ke) nhung chua tung duoc thiet ke | Them 2 bang `PhieuKiemKe` + `ChiTietKiemKe` |
| SRS yeu cau "moi thay doi ton kho phai co log truy vet" nhung chua co bang nao dap ung | Them bang `NhatKyTonKho` + ghi log tu dong trong moi stored procedure |
| `user.role` co gia tri mac dinh `"staff"` khong khop 4 vai tro thuc te (Admin/QL/NV/KT) | Doi thanh CHECK constraint dung 4 vai tro, khong co gia tri mac dinh sai |
| Khong co co che nao chan ton kho am hay xuat vuot ton o tang CSDL | Them `CHECK (SoLuongTon >= 0)` + stored procedure `sp_XacNhanPhieuXuat` kiem tra du ton kho cho **toan bo** dong truoc khi tru (all-or-nothing, co rollback) |

## 5. Danh sach nen chup anh lam minh chung nop bai

1. **SQL Server Object Explorer** trong Visual Studio — cay database `QuanLyKho_Chazhidu` mo rong du Bang/View/Programmability de thay toan bo doi tuong.
2. Ket qua **MINH CHUNG 1** trong `MinhChung.sql` — CHECK constraint chan gia am.
3. Ket qua **MINH CHUNG 2** — bang so sanh ton kho truoc/sau khi thu xuat vuot ton, cho thay rollback hoat dong dung (ton kho khong doi).
4. Ket qua **MINH CHUNG 3a/3b** — 2 view canh bao ton thap / sap het han tra ve dung danh sach.
5. Ket qua **MINH CHUNG 5** — bang `NhatKyTonKho` cho thay toan bo lich su nhap/xuat/dieu chinh duoc ghi lai tu dong, kem nguoi thuc hien va thoi diem.
6. Ket qua **MINH CHUNG 6** — phieu kiem ke phat hien chenh lech va cot `ChenhLech` tu tinh (computed column).
7. (Tuy chon) Diagram: trong SSMS, chuot phai **Database Diagrams > New Database Diagram**, them toan bo bang vao de co so do ERD truc quan chup kem bao cao.

## 6. Tai khoan mau (dang nhap demo cho nhom Backend/Frontend dung chung)

| TenDangNhap | VaiTro | Ghi chu |
|---|---|---|
| admin01 | Admin | |
| ql01 | QuanLyKho | |
| nv01 | NhanVienKho | |
| kt01 | KeToan | |

Mat khau demo dung chung: `Password123!` — duoc luu duoi dang hash bang
`HASHBYTES('SHA2_256', ...)` chi de minh hoa co ma hoa o tang CSDL. **Luu y cho
nhom Backend**: khi lam that, nen hash bang bcrypt/Argon2 kem salt o tang ung
dung (dung yeu cau NFR1 trong SRS), khong dung SHA2 thuan vi khong co salt.

## 7. Nhung phan da co y de ngo (do thuoc nhiem vu Backend, khong phai Database)

- Khong viet logic phan quyen chi tiet theo API (chi co `CHECK` gioi han 4 gia tri `VaiTro`) — tang Backend se enforce phan quyen theo vai tro khi goi cac stored procedure nay.
- Khong co login/user SQL Server rieng cho tung vai tro (SQL Server-level security) — neu thay yeu cau them, minh co the bo sung `CREATE LOGIN`/`CREATE USER`/`GRANT EXECUTE` theo vai tro.
- Ma hoa mat khau chi la demo o muc CSDL, thuc te nen xu ly o Backend.
