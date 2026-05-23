-- ============================================
-- BỔ SUNG BẢNG BorrowDetail CHO DB ĐÃ TỒN TẠI
-- Chạy 1 lần trên DB LibraryDB
-- ============================================
USE LibraryDB;
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='BorrowDetail' AND xtype='U')
BEGIN
    CREATE TABLE BorrowDetail (
        BorrowID INT NOT NULL,
        BookID   INT NOT NULL,
        Quantity INT NOT NULL DEFAULT 1,
        CONSTRAINT PK_BorrowDetail PRIMARY KEY (BorrowID, BookID),
        CONSTRAINT FK_BorrowDetail_Borrow FOREIGN KEY (BorrowID)
            REFERENCES BorrowRecord(BorrowID) ON DELETE CASCADE,
        CONSTRAINT FK_BorrowDetail_Book FOREIGN KEY (BookID)
            REFERENCES Book(BookID)
    );
    PRINT N'Đã tạo bảng BorrowDetail';
END
ELSE
    PRINT N'Bảng BorrowDetail đã tồn tại';
GO
