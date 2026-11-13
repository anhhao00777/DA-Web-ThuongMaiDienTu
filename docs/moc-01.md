# MỐC 1 - TỔNG KẾT THIẾT KẾ HỆ THỐNG BOOKSTORE

## Thông tin đề tài
**Tên đề tài:** Website bán sách BookStore
**Mô tả:**
Hệ thống thương mại điện tử cho phép khách hàng tìm kiếm, xem thông tin sách, quản lý giỏ hàng, đặt hàng và theo dõi đơn hàng.
Quản trị viên có thể quản lý sản phẩm, danh mục, người dùng và đơn hàng.

**Phạm vi thực hiện (Mức B):**
- TM-01: Trang chủ
- TM-02: Tìm kiếm, lọc sản phẩm
- TM-03: Xem chi tiết sản phẩm
- TM-04: Đăng ký, đăng nhập
- TM-05: Giỏ hàng
- TM-06: Đặt hàng COD
- TM-07: Đơn hàng của tôi
- TM-08: Hồ sơ cá nhân
- TM-11: Quản lý danh mục
- TM-12: Quản lý sản phẩm
- TM-13: Quản lý đơn hàng
- TM-14: Quản lý người dùng

## Công nghệ sử dụng
### Backend

- ASP.NET Core MVC
- C#
- Entity Framework Core

### Frontend
- Razor View
- HTML5
- CSS3
- Bootstrap 5

### Database
- SQL Server

### Công cụ hỗ trợ
- Git & GitHub
- Trello
- Draw.io
- Visual Studio

## Kiến trúc hệ thống
### Presentation Layer
- Views
- Razor Pages
- HTML/CSS/JavaScript

Chức năng:
- Hiển thị giao diện
- Thu thập dữ liệu từ người dùng
- Gửi yêu cầu đến Controller

### Business Layer

- Controllers
- Services

Chức năng:
- Xử lý nghiệp vụ
- Kiểm tra dữ liệu
- Thực hiện các quy tắc nghiệp vụ

### Data Access Layer

- Repository
- Entity Framework Core
- SQL Server

Chức năng:
- Truy xuất dữ liệu
- Thêm, sửa, xóa dữ liệu
- Thực hiện transaction

---

## Thiết kế cơ sở dữ liệu (ERD)
Hệ thống BookStore được thiết kế gồm 6 bảng chính:
- Users
- Categories
- Products
- CartItems
- Orders
- OrderItems

### Bảng Users
Lưu thông tin tài khoản người dùng và quản trị viên.
| Cột | Kiểu dữ liệu | Ràng buộc |
|------|------|------|
| Id | int | PK |
| Email | varchar(150) | Unique, Not Null |
| PasswordHash | varchar(255) | Not Null |
| FullName | nvarchar(100) | Not Null |
| Phone | varchar(20) | |
| Address | nvarchar(255) | |
| Role | varchar(20) | Not Null |
| IsActive | boolean | |
| IsDeleted | boolean | |
| CreatedAt | timestamp | |

### Bảng Categories
Lưu danh mục sách.
| Cột | Kiểu dữ liệu | Ràng buộc |
|------|------|------|
| Id | int | PK |
| Name | nvarchar(100) | Not Null |
| Description | nvarchar(500) | |
| IsDeleted | boolean | |
| CreatedAt | timestamp | |

### Bảng Products
Lưu thông tin sản phẩm (sách).
| Cột | Kiểu dữ liệu | Ràng buộc |
|------|------|------|
| Id | int | PK |
| CategoryId | int | FK → Categories(Id) |
| Name | nvarchar(200) | Not Null |
| Author | nvarchar(100) | |
| Publisher | nvarchar(100) | |
| Description | nvarchar(1000) | |
| Price | decimal(18,2) | Not Null |
| Stock | int | Not Null |
| ImageUrl | varchar(255) | |
| IsActive | boolean | |
| IsDeleted | boolean | |
| CreatedAt | timestamp | |

### Bảng CartItems
Lưu các sản phẩm trong giỏ hàng của người dùng.
| Cột | Kiểu dữ liệu | Ràng buộc |
|------|------|------|
| Id | int | PK |
| UserId | int | FK → Users(Id) |
| ProductId | int | FK → Products(Id) |
| Quantity | int | Not Null |
| CreatedAt | timestamp | |

### Bảng Orders
Lưu thông tin đơn hàng.
| Cột | Kiểu dữ liệu | Ràng buộc |
|------|------|------|
| Id | int | PK |
| UserId | int | FK → Users(Id) |
| CustomerName | nvarchar(100) | Not Null |
| Phone | varchar(20) | Not Null |
| Address | nvarchar(255) | Not Null |
| Note | nvarchar(500) | |
| TotalAmount | decimal(18,2) | Not Null |
| Status | varchar(30) | Not Null |
| CreatedAt | timestamp | |

### Bảng OrderItems
Lưu chi tiết từng sản phẩm thuộc đơn hàng.
| Cột | Kiểu dữ liệu | Ràng buộc |
|------|------|------|
| Id | int | PK |
| OrderId | int | FK → Orders(Id) |
| ProductId | int | FK → Products(Id) |
| Quantity | int | Not Null |
| Price | decimal(18,2) | Not Null |
| CreatedAt | timestamp | |

###  Quan hệ giữa các bảng
- Category 1 - N Product
- User 1 - N CartItem
- Product 1 - N CartItem
- User 1 - N Order
- Order 1 - N OrderItem
- Product 1 - N OrderItem

---

## Use Case chính

### Khách vãng lai

- Xem trang chủ
- Tìm kiếm sản phẩm
- Xem chi tiết sản phẩm
- Đăng ký
- Đăng nhập

### Khách hàng
- Quản lý giỏ hàng
- Đặt hàng
- Theo dõi đơn hàng
- Cập nhật hồ sơ cá nhân
- Đăng xuất

### Quản trị viên
- Quản lý danh mục
- Quản lý sản phẩm
- Quản lý người dùng
- Quản lý đơn hàng

---

## Danh sách User Story
### TM-01 Trang chủ
Là khách vãng lai, tôi muốn xem danh sách sách mới để có thể khám phá sản phẩm.

### TM-02 Tìm kiếm sản phẩm
Là khách vãng lai, tôi muốn tìm kiếm và lọc sách để nhanh chóng tìm được sản phẩm mong muốn.

### TM-03 Xem chi tiết sản phẩm

Là khách vãng lai, tôi muốn xem đầy đủ thông tin sách trước khi mua.

### TM-04 Đăng ký, đăng nhập
Là người dùng, tôi muốn đăng ký và đăng nhập để sử dụng các chức năng mua hàng.

### TM-05 Giỏ hàng
Là khách hàng, tôi muốn thêm, sửa và xóa sản phẩm trong giỏ hàng.

### TM-06 Đặt hàng
Là khách hàng, tôi muốn tạo đơn hàng để mua các sản phẩm đã chọn.

### TM-07 Đơn hàng của tôi
Là khách hàng, tôi muốn xem và hủy đơn hàng khi còn ở trạng thái chờ xác nhận.

### TM-08 Hồ sơ cá nhân
Là khách hàng, tôi muốn cập nhật thông tin cá nhân và đổi mật khẩu.

### TM-11 Quản lý danh mục
Là quản trị viên, tôi muốn quản lý các danh mục sản phẩm.

### TM-12 Quản lý sản phẩm
Là quản trị viên, tôi muốn quản lý sản phẩm trong hệ thống.

### TM-13 Quản lý đơn hàng
Là quản trị viên, tôi muốn cập nhật trạng thái đơn hàng.

### TM-14 Quản lý người dùng
Là quản trị viên, tôi muốn khóa hoặc mở khóa tài khoản người dùng.

## Kế hoạch Sprint S2
### TV1
- TM-14 Quản lý người dùng
- TM-08 Hồ sơ cá nhân
- Theo dõi tiến độ Sprint

### TV2
- Hoàn thiện TM-04 Đăng nhập
- Bắt đầu TM-06 Đặt hàng

### TV3
- TM-01 Trang chủ
- TM-02 Tìm kiếm, lọc sản phẩm
- TM-03 Chi tiết sản phẩm

### TV4
- TM-11 Quản lý danh mục
- TM-12 Quản lý sản phẩm

### TV5
- TM-05 Giỏ hàng
- TM-07 Đơn hàng của tôi
- Kiểm thử và review Pull Request
