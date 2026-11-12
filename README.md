# EcoWebApp - Website Thương Mại Điện Tử (Bán Sách)

Dự án xây dựng website thương mại điện tử bán sách trực tuyến (hỗ trợ thanh toán khi nhận hàng - COD) bằng ASP.NET Core MVC và Entity Framework Core[cite: 1, 11].

## 🚀 Hướng dẫn Cài đặt & Chạy Dự án (Local Setup)

### 1. Yêu cầu môi trường
- **.NET SDK 8.0**
- **SQL Server**

### 2. Các bước khởi chạy dự án

1. **Clone dự án và di chuyển vào thư mục gốc:**

       git clone https://github.com/anhhao00777/DA-Web-ThuongMaiDienTu.git
       cd DA-Web-ThuongMaiDienTu

## Cài đặt Cơ sở dữ liệu (Cách cấu hình ORM trực tiếp)

1. Mở file `appsettings.example.json` và lưu thành (Save As) `appsettings.Development.json`.
2. Thay đổi `YOUR_PASSWORD` bằng mật khẩu SQL Server của máy bạn.
1.  chạy lệnh nữa lần đầu pull về: dotnet tool install --global dotnet-ef
3. Mở Terminal (Package Manager Console) chạy lệnh tạo DB: `dotnet ef database update`
4. Chạy dự án, vào đường dẫn `https://localhost:<port>/connectcheck` để xem kết quả.
🔑 Tài khoản Demo (Dữ liệu mẫu từ DataSeeder)

| Vai trò | Username | Email đăng nhập | Mật khẩu |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin` | `admin@gmail.com` | `AdminPassword1!` |
| **Khách hàng** | `user1` | `user1@example.com` | `Password1!` |