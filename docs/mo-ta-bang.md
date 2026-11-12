# Đặc tả Cơ sở dữ liệu – Website Thương mại điện tử (Bán sách)

- **Hệ quản trị CSDL**: SQL Server (Entity Framework Core)
- **Mức chuẩn hóa**: Đạt chuẩn **3NF (Third Normal Form)**
- **Sơ đồ ERD**: `docs/database/erd-final.png`

---

## 1. Chi tiết cấu trúc 6 bảng

### 1.1. Bảng `users` (Người dùng)
Lưu trữ thông tin tài khoản khách hàng và quản trị viên.

| Tên cột         | Kiểu dữ liệu    | Khóa / Ràng buộc                 | Mô tả                             |
| :---            | :---            | :---                             | :---                              |
| `id`            | `INT`           | `PK`, `IDENTITY(1,1)`            | Mã định danh người dùng           |
| `full_name`     | `NVARCHAR(100)` | `NOT NULL`                       | Họ và tên hiển thị                |
| `email`         | `VARCHAR(150)`  | `UNIQUE`, `NOT NULL`             | Email đăng nhập (duy nhất)        |
| `password_hash` | `VARCHAR(255)`  | `NOT NULL`                       | Mật khẩu đã được băm bảo mật      |
| `phone`         | `VARCHAR(20)`   | `NULL`                           | Số điện thoại liên hệ             |
| `address`       | `NVARCHAR(255)` | `NULL`                           | Địa chỉ mặc định                  |
| `role`          | `VARCHAR(20)`   | `NOT NULL`, `DEFAULT 'customer'` | Vai trò (`customer` hoặc `admin`) |
| `created_at`    | `DATETIME2`     | `NOT NULL`, `DEFAULT GETDATE()`  | Thời điểm tạo tài khoản           |

### 1.2. Bảng `categories` (Danh mục sách)
Phân loại các đầu sách trên hệ thống.

| Tên cột       | Kiểu dữ liệu    | Khóa / Ràng buộc                | Mô tả                                  |
| :---          | :---            | :---                            | :---                                   |
| `id`          | `INT`           | `PK`, `IDENTITY(1,1)`           | Mã định danh danh mục                  |
| `name`        | `NVARCHAR(100)` | `NOT NULL`                      | Tên danh mục (VD: Văn học, Kỹ năng...) |
| `description` | `NVARCHAR(500)` | `NULL`                          | Mô tả ngắn về danh mục                 |
| `created_at`  | `DATETIME2`     | `NOT NULL`, `DEFAULT GETDATE()` | Thời điểm tạo danh mục                 |

### 1.3. Bảng `products` (Sản phẩm / Sách)
Lưu trữ thông tin chi tiết từng đầu sách và số lượng tồn kho.

| Tên cột          | Kiểu dữ liệu    | Khóa / Ràng buộc                          | Mô tả                        |
| :---             | :---            | :---                                      | :---                         |
| `id`             | `INT`           | `PK`, `IDENTITY(1,1)`                     | Mã định danh sản phẩm        |
| `category_id`    | `INT`           | `FK -> categories(id)`, `NOT NULL`        | Mã danh mục chứa sách        |
| `name`           | `NVARCHAR(200)` | `NOT NULL`                                | Tên sách                     |
| `description`    | `NVARCHAR(MAX)` | `NULL`                                    | Mô tả nội dung, tác giả, NXB |
| `price`          | `DECIMAL(18,2)` | `NOT NULL`, `CHECK (price >= 0)`          | Giá bán hiện tại             |
| `stock_quantity` | `INT`           | `NOT NULL`, `CHECK (stock_quantity >= 0)` | Số lượng sách tồn kho        |
| `image_url`      | `VARCHAR(500)`  | `NULL`                                    | Đường dẫn ảnh bìa sách       |
| `created_at`     | `DATETIME2`     | `NOT NULL`, `DEFAULT GETDATE()`           | Thời điểm thêm sách          |

### 1.4. Bảng `cart_items` (Chi tiết giỏ hàng)
Lưu trữ tạm thời các sản phẩm khách hàng đã thêm vào giỏ trước khi đặt hàng.

| Tên cột      | Kiểu dữ liệu | Khóa / Ràng buộc                   | Mô tả                     |
| :---         | :---         | :---                               | :---                      |
| `id`         | `INT`        | `PK`, `IDENTITY(1,1)`              | Mã định danh mục giỏ hàng |
| `user_id`    | `INT`        | `FK -> users(id)`, `NOT NULL`      | Mã khách hàng sở hữu giỏ  |
| `product_id` | `INT`        | `FK -> products(id)`, `NOT NULL`   | Mã sách được chọn         |
| `quantity`   | `INT`        | `NOT NULL`, `CHECK (quantity > 0)` | Số lượng sách trong giỏ   |
| `created_at` | `DATETIME2`  | `NOT NULL`, `DEFAULT GETDATE()`    | Thời điểm thêm vào giỏ    |

### 1.5. Bảng `orders` (Đơn hàng)
Lưu thông tin tổng quan của đơn đặt hàng (thanh toán khi nhận hàng - COD).

| Tên cột            | Kiểu dữ liệu    | Khóa / Ràng buộc                        | Mô tả                                                                     |
| :---               | :---            | :---                                    | :---                                                                      |
| `id`               | `INT`           | `PK`, `IDENTITY(1,1)`                   | Mã đơn hàng                                                               |
| `user_id`          | `INT`           | `FK -> users(id)`, `NOT NULL`           | Mã khách hàng đặt mua                                                     |
| `total_amount`     | `DECIMAL(18,2)` | `NOT NULL`, `CHECK (total_amount >= 0)` | Tổng giá trị đơn hàng                                                     |
| `status`           | `VARCHAR(50)`   | `NOT NULL`, `DEFAULT 'pending'`         | Trạng thái (`pending`, `processing`, `shipped`, `delivered`, `cancelled`) |
| `shipping_address` | `NVARCHAR(255)` | `NOT NULL`                              | Địa chỉ nhận hàng của đơn                                                 |
| `created_at`       | `DATETIME2`     | `NOT NULL`, `DEFAULT GETDATE()`         | Thời điểm đặt hàng                                                        | 

### 1.6. Bảng `order_items` (Chi tiết đơn hàng)
Bảng trung gian phân rã quan hệ nhiều-nhiều giữa `orders` và `products`.

| Tên cột      | Kiểu dữ liệu          | Khóa / Ràng buộc                     | Mô tả                               |
| :---         | :---                  | :---                                 | :---                                |
| `id`         | `INT`                 | `PK`, `IDENTITY(1,1)`                | Mã chi tiết đơn hàng                |
| `order_id`   | `INT`                 | `FK -> orders(id)`, `NOT NULL`       | Mã đơn hàng chứa sản phẩm           |
| `product_id` | `INT`                 | `FK -> products(id)`, `NOT NULL`     | Mã sách đã đặt mua                  |
| `quantity`   | `INT`                 | `NOT NULL`, `CHECK (quantity > 0)`   | Số lượng sách đã mua                |
| `unit_price` | `DECIMAL(18,2)`       | `NOT NULL`, `CHECK (unit_price >= 0)`| Đơn giá sách tại thời điểm chốt đơn |
| `created_at` | `DATETIME2`           | `NOT NULL`, `DEFAULT GETDATE()`      | Thời điểm ghi nhận chi tiết đơn     |

---

## 2. Danh sách Chỉ mục (Indexes)

| Bảng       | Cột đánh Index                        | Mục đích tối ưu                                                                    |
| :---       | :---                                  | :---                                                                               |
| `users`    | `email` (Unique Index)                | Tăng tốc kiểm tra đăng nhập và chống trùng lặp email                               |
| `products` | `name`                                | Tăng tốc tìm kiếm sách theo từ khóa trên trang chủ/danh sách                       |
| `products` | `category_id`                         | Tăng tốc lọc danh sách sách theo từng danh mục                                     |
| `orders`   | `(user_id, status)` (Composite Index) | Tăng tốc truy vấn lịch sử đơn hàng của khách và lọc đơn theo trạng thái phía Admin |

---

## 3. Lập luận thiết kế quan trọng

1. **Vì sao tách bảng `order_items`?**
   - Giữa `orders` và `products` tồn tại mối quan hệ **Nhiều – Nhiều (N–N)** (một đơn hàng có thể mua nhiều cuốn sách, và một cuốn sách có thể nằm trong nhiều đơn hàng khác nhau).
   - Việc tách thành bảng trung gian `order_items` giúp loại bỏ thuộc tính đa trị, đưa lược đồ về đạt chuẩn **3NF**, đồng thời lưu trữ độc lập số lượng (`quantity`) và đơn giá (`unit_price`) của từng đầu sách trong mỗi đơn.
2. **Vì sao lưu `unit_price` (giá lúc mua) trong `order_items`?**
   - Giá bán ở bảng `products.price` là giá hiện hành và có thể thay đổi theo thời gian (khuyến mãi, điều chỉnh giá bìa).
   - Nếu không lưu `unit_price` tại thời điểm đặt hàng mà chỉ nối bảng lấy `products.price`, toàn bộ hóa đơn và doanh thu quá khứ sẽ bị biến đổi sai lệch mỗi khi cửa hàng cập nhật giá sách mới.
