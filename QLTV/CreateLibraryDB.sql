-- ============================================
-- SCRIPT TẠO DATABASE THƯ VIỆN (LibraryDB)
-- Dùng cho project QLTV
-- ============================================

-- Tạo database
CREATE DATABASE LibraryDB;
GO

USE LibraryDB;
GO

-- 1. Bảng Thể loại sách
CREATE TABLE Category (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL,
    Description NVARCHAR(250)
);
GO

-- 2. Bảng Nhà xuất bản
CREATE TABLE Publisher (
    PublisherID INT IDENTITY(1,1) PRIMARY KEY,
    PublisherName NVARCHAR(35) NOT NULL,
    Address NVARCHAR(250) NOT NULL,
    Phone NVARCHAR(11) NOT NULL,
    Email NVARCHAR(30)
);
GO

-- 3. Bảng Sách
CREATE TABLE Book (
    BookID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryID INT NOT NULL,
    PublisherID INT NOT NULL,
    BookTitle NVARCHAR(100) NOT NULL,
    Author NVARCHAR(50),
    PublishYear INT,
    Quantity INT DEFAULT 0,
    Description NVARCHAR(250),
    FOREIGN KEY (CategoryID) REFERENCES Category(CategoryID),
    FOREIGN KEY (PublisherID) REFERENCES Publisher(PublisherID)
);
GO

-- 4. Bảng Nhân viên
CREATE TABLE Employee (
    EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeName NVARCHAR(50) NOT NULL,
    DateOfBirth DATETIME,
    Gender INT,
    Address NVARCHAR(150),
    Phone NVARCHAR(12) NOT NULL,
    Email NVARCHAR(50),
    StartDate DATETIME NOT NULL,
    Description NVARCHAR(50)
);
GO

-- 5. Bảng Độc giả
CREATE TABLE Reader (
    ReaderID INT IDENTITY(1,1) PRIMARY KEY,
    ReaderName NVARCHAR(50) NOT NULL,
    Address NVARCHAR(250),
    Phone NVARCHAR(11),
    Email NVARCHAR(30),
    BorrowCount INT DEFAULT 0
);
GO

-- 6. Bảng Phiếu mượn
CREATE TABLE BorrowRecord (
    BorrowID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL,
    ReaderID INT NOT NULL,
    BorrowDate DATETIME NOT NULL,
    ReturnDate DATETIME,
    TotalBooks INT DEFAULT 0,
    FOREIGN KEY (EmployeeID) REFERENCES Employee(EmployeeID),
    FOREIGN KEY (ReaderID) REFERENCES Reader(ReaderID)
);
GO

-- 7. Bảng Tài khoản
CREATE TABLE Account (
    AccountID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(250) NOT NULL,
    Role NVARCHAR(20) DEFAULT 'User'
);
GO

-- ============================================
-- DỮ LIỆU MẪU
-- ============================================

-- Tài khoản Admin mặc định
INSERT INTO Account (Username, Password, Role) VALUES
('admin', 'abc@123', 'Admin');
GO

-- Thể loại sách
INSERT INTO Category (CategoryName, Description) VALUES 
(N'Văn học', N'Sách văn học trong và ngoài nước'),
(N'Khoa học', N'Sách khoa học tự nhiên và ứng dụng'),
(N'Công nghệ thông tin', N'Sách lập trình, mạng máy tính'),
(N'Kinh tế', N'Sách kinh tế, quản trị kinh doanh'),
(N'Lịch sử', N'Sách lịch sử Việt Nam và thế giới');
GO

-- Nhà xuất bản
INSERT INTO Publisher (PublisherName, Address, Phone, Email) VALUES
(N'NXB Kim Đồng', N'55 Quang Trung, Hà Nội', '02438220102', 'info@nxbkimdong.vn'),
(N'NXB Trẻ', N'161B Lý Chính Thắng, TP.HCM', '02839316289', 'info@nxbtre.com.vn'),
(N'NXB Giáo dục', N'81 Trần Hưng Đạo, Hà Nội', '02438220801', 'giaoduc@nxb.vn');
GO

-- Độc giả
INSERT INTO Reader (ReaderName, Address, Phone, Email, BorrowCount) VALUES
(N'Nguyễn Văn An', N'12 Lê Lợi, Q.1, TP.HCM', '0901234567', 'an.nguyen@email.com', 5),
(N'Trần Thị Bình', N'45 Nguyễn Huệ, Q.1, TP.HCM', '0912345678', 'binh.tran@email.com', 3),
(N'Lê Hoàng Nam', N'78 Hai Bà Trưng, Q.3, TP.HCM', '0923456789', 'nam.le@email.com', 8);
GO

PRINT N'Database LibraryDB đã được tạo thành công!';
GO
