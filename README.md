# EcoWebApp

## 🚀 Hướng dẫn Cài đặt & Chạy Dự án (Local Setup)

### 1. Yêu cầu môi trường
* .NET SDK 8.0 (hoặc bản nhóm đang sử dụng)
* SQL Server / MySQL

### 2. Các bước khởi chạy dự án
1. Clone dự án và di chuyển vào thư mục:
   ```bash
   git clone [https://github.com/anhhao00777/DA-Web-ThuongMaiDienTu.git](https://github.com/anhhao00777/DA-Web-ThuongMaiDienTu.git)
   cd DA-Web-ThuongMaiDienTu# EcoWebApp

## 🚀 Hướng dẫn Cài đặt & Chạy Dự án (Local Setup)

### 1. Yêu cầu môi trường
* .NET SDK 8.0 (hoặc bản nhóm đang sử dụng)
* SQL Server / MySQL

### 2. Các bước khởi chạy dự án
1. Clone dự án và di chuyển vào thư mục:
   ```bash
   git clone [https://github.com/anhhao00777/DA-Web-ThuongMaiDienTu.git](https://github.com/anhhao00777/DA-Web-ThuongMaiDienTu.git)
   cd DA-Web-ThuongMaiDienTu

## Cài đặt Cơ sở dữ liệu (Cách cấu hình ORM trực tiếp)

1. Mở file `appsettings.example.json` và lưu thành (Save As) `appsettings.Development.json`.
2. Thay đổi `YOUR_PASSWORD` bằng mật khẩu SQL Server của máy bạn.
1.  chạy lệnh nữa lần đầu pull về: dotnet tool install --global dotnet-ef
3. Mở Terminal (Package Manager Console) chạy lệnh tạo DB: `dotnet ef database update`
4. Chạy dự án, vào đường dẫn `https://localhost:<port>/connectcheck` để xem kết quả.


## 🛠 Khởi tạo Cơ sở Dữ liệu & Seed Dữ liệu (Database Setup)

### 1. Cấu hình Chuỗi kết nối (Connection String)
Tạo tệp `appsettings.json` ở thư mục gốc (sao chép từ `appsettings.json.example`) và cập nhật thông số kết nối CSDL SQL Server của bạn:

```json
{
  "ConnectionStrings": {
    "Connection": "Server=(localdb)\\mssqllocaldb;Database=BanSach_DB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
Mở Terminal tại thư mục gốc dự án và chạy lệnh sau để khởi tạo toàn bộ 6 bảng chuẩn 3NF cùng hệ thống ASP.NET Core Identity:
dotnet ef database update

(Trong trường hợp cần tạo lại file Migration mới từ đầu):
dotnet ef migrations add InitialCreate

3. Nạp (Seed) Dữ liệu Mẫu
Khởi chạy ứng dụng để tự động thực thi DataSeeder (tạo sẵn 1 Admin, 10 Khách hàng, 5 Danh mục, 30 Sách tiếng Việt và 10 Đơn hàng mẫu):
dotnet run

Dấu hiệu thành công: Màn hình Console xuất hiện thông báo Database seeded successfully..

### Các lệnh Git cuối cùng để nộp Pull Request:

Sau khi cập nhật xong `README.md`, bạn chạy chuỗi lệnh sau để hoàn thành nhiệm vụ:

```powershell
# 1. Commit file README.md
git add README.md
git commit -m "docs: cap nhat huong dan migration va seed du lieu trong README"

# 2. Push toàn bộ thay đổi lên GitHub
git push origin feature/database