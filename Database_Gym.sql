-- 1. T?o Database
CREATE DATABASE GymManagement;
GO

USE GymManagement;
GO

-- 2. T?o b?ng Tài Kho?n (Dành cho ??ng nh?p c?a Admin/Staff)
CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50) PRIMARY KEY,
    MatKhau VARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(20) NOT NULL -- L?u giá tr?: 'Admin' ho?c 'Staff'
);

-- 3. T?o b?ng Gói T?p (Các d?ch v? phòng Gym cung c?p)
CREATE TABLE GoiTap (
    MaGoi INT IDENTITY(1,1) PRIMARY KEY, -- T? ??ng t?ng t? 1
    TenGoi NVARCHAR(100) NOT NULL,       -- Ch? N ?? gõ ti?ng Vi?t có d?u
    GiaTien DECIMAL(18, 0) NOT NULL,
    ThoiHanThang INT NOT NULL            -- Th?i h?n tính b?ng tháng (1, 3, 6, 12)
);

-- 4. T?o b?ng H?i Viên (Khách hàng)
CREATE TABLE HoiVien (
    MaHV INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15) UNIQUE,      -- S?T không ???c trùng nhau
    NgayThamGia DATE DEFAULT GETDATE()   -- M?c ??nh l?y ngày gi? hi?n t?i
);

-- 5. T?o b?ng ??ng Ký Gói (Hóa ??n/Giao d?ch gi?a H?i viên và Gói t?p)
CREATE TABLE DangKyGoi (
    MaDangKy INT IDENTITY(1,1) PRIMARY KEY,
    MaHV INT NOT NULL,
    MaGoi INT NOT NULL,
    NgayDangKy DATE DEFAULT GETDATE(),
    NgayHetHan DATE NOT NULL,
    TongTien DECIMAL(18, 0) NOT NULL,
    
    -- Thi?t l?p Khóa ngo?i liên k?t các b?ng
    FOREIGN KEY (MaHV) REFERENCES HoiVien(MaHV),
    FOREIGN KEY (MaGoi) REFERENCES GoiTap(MaGoi)
);

-- 6. Chèn s?n m?t tài kho?n Admin m?c ??nh ?? test ??ng nh?p
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro) 
VALUES ('admin', '123456', 'Admin');