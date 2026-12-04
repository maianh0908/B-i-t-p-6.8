# BÀI 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BILLIARDS CLUB MANAGEMENT SYSTEM)

- **Sinh viên thực hiện:** Mai Thị Nguyệt Ánh
- **Lớp:** D19CNPM3
- **Mã sinh viên:** 24810310188

## 1. Kiến trúc hệ thống
Hệ thống được xây dựng bằng C# WinForms (.NET Framework) và SQL Server theo kiến trúc phân tầng **3-Tier**:
- **DTO:** `BanBidaDTO`, `MenuDichVuDTO`, `HoaDonDTO`, `ChiTietHoaDonDTO`
- **DAL:** `DBConnection`, `BanBidaDAL`, `MenuDichVuDAL`, `HoaDonDAL` (Disconnected Model & `SqlTransaction`), `ThongKeDAL`
- **BUS:** `BanBidaBUS`, `MenuDichVuBUS`, `HoaDonBUS` (tính tiền giờ block 15 phút, kiểm tra tồn kho), `ThongKeBUS` (xuất báo cáo CSV)
- **GUI:** `frmMain`, `frmThanhToan`, `frmStatistics`, `frmQuanLyMenu`

## 2. Hướng dẫn cài đặt & chạy chương trình
1. Mở SQL Server Management Studio (SSMS), chạy toàn bộ file `Database/ScriptDB.sql` để tạo cơ sở dữ liệu `BilliardsDB` và dữ liệu mẫu.
2. Mở file `src/BilliardsClub.sln` bằng Visual Studio.
3. Kiểm tra chuỗi kết nối trong `src/DAL/DBConnection.cs` (mặc định `Data Source=.;Initial Catalog=BilliardsDB;Integrated Security=True`).
4. Nhấn **F5** để khởi chạy ứng dụng.

## 3. Hình ảnh minh họa chức năng
### 3.1. Sơ đồ bàn trực quan & đếm giờ thời gian thực
![Sơ đồ bàn](docs/681.png)

### 3.2. Gọi đồ uống & thuê phụ kiện (Disconnected Model)
![Gọi dịch vụ](docs/682.png)

### 3.3. Tính tiền & thanh toán giao dịch (SqlTransaction)
![Thanh toán](docs/683.png)

### 3.4. Báo cáo cơ cấu doanh thu & hiệu suất bàn
![Báo cáo doanh thu](docs/684.png)

### 3.5. Top dịch vụ bán chạy & cảnh báo tồn kho
![Cảnh báo tồn kho](docs/685.png)