IF DB_ID(N'CuaHangTraiCay') IS NULL
BEGIN
    CREATE DATABASE [CuaHangTraiCay];
END
GO

USE [CuaHangTraiCay];
GO

IF OBJECT_ID(N'dbo.HangSanXuat', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HangSanXuat (
        MaHang INT NOT NULL PRIMARY KEY,
        TenHang NVARCHAR(100) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.SanPham', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SanPham (
        MaSP INT NOT NULL PRIMARY KEY,
        TenSP NVARCHAR(100) NULL,
        SoLuong INT NULL,
        DonGia DECIMAL(10, 2) NULL,
        HinhAnh NVARCHAR(50) NULL,
        MaHang INT NULL,
        CONSTRAINT FK_SanPham_HangSanXuat FOREIGN KEY (MaHang) REFERENCES dbo.HangSanXuat(MaHang)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.HangSanXuat WHERE MaHang = 1)
    INSERT INTO dbo.HangSanXuat (MaHang, TenHang) VALUES (1, N'Hoa Quả Miền Bắc');
IF NOT EXISTS (SELECT 1 FROM dbo.HangSanXuat WHERE MaHang = 2)
    INSERT INTO dbo.HangSanXuat (MaHang, TenHang) VALUES (2, N'Nông Sản Miền Nam');
IF NOT EXISTS (SELECT 1 FROM dbo.HangSanXuat WHERE MaHang = 3)
    INSERT INTO dbo.HangSanXuat (MaHang, TenHang) VALUES (3, N'Vườn Trái Cây Xuất Khẩu');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.SanPham WHERE MaSP = 1)
    INSERT INTO dbo.SanPham (MaSP, TenSP, SoLuong, DonGia, HinhAnh, MaHang) VALUES (1, N'Táo', 100, 15000.00, N'1.jpg', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.SanPham WHERE MaSP = 2)
    INSERT INTO dbo.SanPham (MaSP, TenSP, SoLuong, DonGia, HinhAnh, MaHang) VALUES (2, N'Cam', 120, 18000.00, N'2.jpg', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.SanPham WHERE MaSP = 3)
    INSERT INTO dbo.SanPham (MaSP, TenSP, SoLuong, DonGia, HinhAnh, MaHang) VALUES (3, N'Chuối', 200, 12000.00, N'3.jpg', 2);
IF NOT EXISTS (SELECT 1 FROM dbo.SanPham WHERE MaSP = 4)
    INSERT INTO dbo.SanPham (MaSP, TenSP, SoLuong, DonGia, HinhAnh, MaHang) VALUES (4, N'Dưa hấu', 80, 25000.00, N'4.jpg', 2);
IF NOT EXISTS (SELECT 1 FROM dbo.SanPham WHERE MaSP = 5)
    INSERT INTO dbo.SanPham (MaSP, TenSP, SoLuong, DonGia, HinhAnh, MaHang) VALUES (5, N'Nho', 90, 30000.00, N'5.jpg', 3);
IF NOT EXISTS (SELECT 1 FROM dbo.SanPham WHERE MaSP = 6)
    INSERT INTO dbo.SanPham (MaSP, TenSP, SoLuong, DonGia, HinhAnh, MaHang) VALUES (6, N'Xoài', 150, 22000.00, N'6.jpg', 3);
IF NOT EXISTS (SELECT 1 FROM dbo.SanPham WHERE MaSP = 7)
    INSERT INTO dbo.SanPham (MaSP, TenSP, SoLuong, DonGia, HinhAnh, MaHang) VALUES (7, N'Dứa', 100, 17000.00, N'7.jpg', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.SanPham WHERE MaSP = 8)
    INSERT INTO dbo.SanPham (MaSP, TenSP, SoLuong, DonGia, HinhAnh, MaHang) VALUES (8, N'Lê', 110, 16000.00, N'8.jpg', 2);
IF NOT EXISTS (SELECT 1 FROM dbo.SanPham WHERE MaSP = 9)
    INSERT INTO dbo.SanPham (MaSP, TenSP, SoLuong, DonGia, HinhAnh, MaHang) VALUES (9, N'Dâu tây', 75, 35000.00, N'9.jpg', 3);
IF NOT EXISTS (SELECT 1 FROM dbo.SanPham WHERE MaSP = 10)
    INSERT INTO dbo.SanPham (MaSP, TenSP, SoLuong, DonGia, HinhAnh, MaHang) VALUES (10, N'Đu đủ', 95, 19000.00, N'10.jpg', 1);
GO
