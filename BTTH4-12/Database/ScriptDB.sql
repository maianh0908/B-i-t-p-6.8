CREATE DATABASE BilliardsDB;
GO
USE BilliardsDB;
GO

CREATE TABLE BanBida (
    MaBan INT PRIMARY KEY IDENTITY(1,1),
    TenBan NVARCHAR(50) NOT NULL,
    LoaiBan NVARCHAR(30) NOT NULL,
    GiaTheoGio DECIMAL(18,2) NOT NULL CHECK (GiaTheoGio >= 0),
    TrangThai NVARCHAR(20) NOT NULL DEFAULT N'Trống'
        CHECK (TrangThai IN (N'Trống', N'Đang chơi', N'Bảo trì'))
);
GO

CREATE TABLE MenuDichVu (
    MaDV INT PRIMARY KEY IDENTITY(1,1),
    TenDV NVARCHAR(100) NOT NULL,
    LoaiDV NVARCHAR(30) NOT NULL
        CHECK (LoaiDV IN (N'Đồ uống', N'Đồ ăn', N'Phụ kiện')),
    DonGia DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
    TonKho INT NOT NULL DEFAULT 0 CHECK (TonKho >= 0)
);
GO

CREATE TABLE HoaDon (
    MaHD INT PRIMARY KEY IDENTITY(1,1),
    MaBan INT NOT NULL FOREIGN KEY REFERENCES BanBida(MaBan),
    GioBatDau DATETIME NOT NULL DEFAULT GETDATE(),
    GioKetThuc DATETIME NULL,
    TienGioChoi DECIMAL(18,2) NOT NULL DEFAULT 0,
    TienDichVu DECIMAL(18,2) NOT NULL DEFAULT 0,
    GiamGia DECIMAL(18,2) NOT NULL DEFAULT 0,
    TrangThai BIT NOT NULL DEFAULT 0
);
GO

CREATE TABLE ChiTietHoaDon (
    MaHD INT NOT NULL FOREIGN KEY REFERENCES HoaDon(MaHD),
    MaDV INT NOT NULL FOREIGN KEY REFERENCES MenuDichVu(MaDV),
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
    PRIMARY KEY (MaHD, MaDV)
);
GO

INSERT INTO BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai) VALUES
(N'Bàn Lỗ 01', N'Pool (Lỗ)', 60000, N'Đang chơi'),
(N'Bàn Lỗ 02', N'Pool (Lỗ)', 60000, N'Trống'),
(N'Bàn Lỗ 03', N'Pool (Lỗ)', 60000, N'Trống'),
(N'Bàn Lỗ 04', N'Pool (Lỗ)', 60000, N'Bảo trì'),
(N'Bàn Carom 01', N'Carom (Phăng)', 80000, N'Đang chơi'),
(N'Bàn Carom 02', N'Carom (Phăng)', 80000, N'Trống'),
(N'Bàn Snooker VIP 01', N'Snooker', 120000, N'Trống'),
(N'Bàn Snooker VIP 02', N'Snooker', 120000, N'Trống');
GO

INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES
(N'Nước tăng lực Sting dâu', N'Đồ uống', 15000, 45),
(N'Nước khoáng Aquafina', N'Đồ uống', 10000, 8),
(N'Bò húc RedBull', N'Đồ uống', 18000, 30),
(N'Trà chanh tươi', N'Đồ uống', 15000, 6),
(N'Mì xào bò trứng', N'Đồ ăn', 35000, 15),
(N'Cơm rang dưa bò', N'Đồ ăn', 45000, 4),
(N'Khoai tây chiên bơ', N'Đồ ăn', 25000, 20),
(N'Thuê gậy Carbon cao cấp', N'Phụ kiện', 50000, 10),
(N'Thuê găng tay bida', N'Phụ kiện', 15000, 25),
(N'Lơ bida Predator', N'Phụ kiện', 20000, 15);
GO

INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1, DATEADD(MINUTE, -52, GETDATE()), NULL, 0, 0, 0, 0),
(5, DATEADD(MINUTE, -85, GETDATE()), NULL, 0, 0, 0, 0),
(2, DATEADD(HOUR, -3, DATEADD(DAY, -2, GETDATE())), DATEADD(HOUR, -1, DATEADD(DAY, -2, GETDATE())), 120000, 65000, 0, 1),
(7, DATEADD(HOUR, -4, DATEADD(DAY, -1, GETDATE())), DATEADD(HOUR, -2, DATEADD(DAY, -1, GETDATE())), 240000, 115000, 20000, 1),
(6, CAST(CONVERT(VARCHAR(10), DATEADD(DAY, -1, GETDATE()), 120) + ' 09:30:00' AS DATETIME),
    CAST(CONVERT(VARCHAR(10), DATEADD(DAY, -1, GETDATE()), 120) + ' 11:30:00' AS DATETIME), 160000, 50000, 0, 1),
(3, CAST(CONVERT(VARCHAR(10), DATEADD(DAY, -1, GETDATE()), 120) + ' 14:00:00' AS DATETIME),
    CAST(CONVERT(VARCHAR(10), DATEADD(DAY, -1, GETDATE()), 120) + ' 16:30:00' AS DATETIME), 150000, 80000, 10000, 1),
(8, CAST(CONVERT(VARCHAR(10), GETDATE(), 120) + ' 19:15:00' AS DATETIME),
    CAST(CONVERT(VARCHAR(10), GETDATE(), 120) + ' 21:45:00' AS DATETIME), 300000, 130000, 0, 1);
GO

INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
(1, 1, 2, 15000),
(1, 5, 1, 35000),
(2, 3, 2, 18000),
(2, 8, 1, 50000),
(3, 1, 2, 15000),
(3, 5, 1, 35000),
(4, 3, 3, 18000),
(4, 6, 1, 45000),
(4, 9, 1, 16000),
(5, 2, 2, 10000),
(5, 4, 2, 15000),
(6, 1, 3, 15000),
(6, 5, 1, 35000),
(7, 3, 2, 18000),
(7, 6, 1, 45000),
(7, 8, 1, 49000);
GO