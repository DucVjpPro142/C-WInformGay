# Hệ Thống Quản Lý Thư Viện (C# WinForms)

Dự án phần mềm quản lý thư viện được xây dựng bằng C# Windows Forms, sử dụng Entity Framework Core (LINQ) và cơ sở dữ liệu SQL Server. Hệ thống cung cấp giao diện hiện đại, phẳng (Flat Design) và tối ưu hóa trải nghiệm người dùng (UX/UI).

## Tính năng chính
* **Xác thực người dùng:** Đăng nhập an toàn với hệ thống kiểm tra trực tiếp qua Database (bảng `Account`).
* **Dashboard Tổng Quan:** Màn hình chính trang bị thẻ thống kê thời gian thực (Real-time statistics) về Đầu sách, Độc giả, Thể loại và Nhà xuất bản.
* **Quản lý Thư viện:**
  * Thêm, Sửa, Xóa (CRUD) Thể loại Sách
  * Quản lý thông tin Độc Giả
  * Quản lý Nhà Xuất Bản
* **Giao diện hiện đại (Modern UI):**
  * Tích hợp tự động hóa định dạng màu sắc cho các nút bấm (Thêm/Lưu/Đóng/Xóa).
  * DataGridView hiển thị dạng Zebra-striping (dòng chẵn lẻ) với padding rõ ràng.
  * Form đăng nhập được thiết kế tràn viền (Borderless) có tính năng kéo thả (Draggable).

## Cài đặt & Chạy dự án
1. Yêu cầu hệ thống:
   * Visual Studio 2022
   * .NET Framework 4.7.2
   * SQL Server
2. Database:
   * Ứng dụng sẽ tự động kết nối bằng chuỗi kết nối: `Data Source=DESKTOP-PBLN8GD\DUCVJPPRO;Initial Catalog=LibraryDB;Integrated Security=True;TrustServerCertificate=True`.
   * Cần tạo Database `LibraryDB` có các bảng tương ứng (Account, Books, Categories, Employees, Publishers, Readers...).
   * Tài khoản mặc định: `admin` / `abc@123`.

## Tác giả
* DucVjpPro142
