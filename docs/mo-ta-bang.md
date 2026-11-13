# TÀI LIỆU MÔ TẢ CHI TIẾT CƠ SỞ DỮ LIỆU (ERD v2 - 3NF)
**Dự án:** Website Thương mại Điện tử Bán sách (Thanh toán COD)  
**Thực hiện:Bùi Lê Ngọc Ngân
**Mã chức năng phụ trách:** TM-11, TM-12  

---

## 1. Dạng chuẩn và Nguyên tắc Thiết kế
Cơ sở dữ liệu được thiết kế đạt **Dạng chuẩn 3 (3NF)** nhằm:
- Phân chia rõ ranh giới trách nhiệm của từng thực thể độc lập.
- Triệt tiêu dữ liệu thừa và tránh các lỗi bất thường khi Thêm (Insertion), Xóa (Deletion), Cập nhật (Update).
- Thiết lập các ràng buộc toàn vẹn dữ liệu chặt chẽ ở cấp CSDL (Min/Max, Unique, Foreign Keys).

---

## 2. Mô tả Chi tiết các Bảng Dữ liệu

### 2.1. Bảng `Users` (Người dùng)
Lưu trữ thông tin tài khoản của khách hàng và quản trị viên.
| Tên Cột |	Kiểu dữ liệu	| Khóa |	Ràng buộc/ Giá trị mặc định	| Mô tả chi tiết |
| -- | -- | -- | -- | -- |
| Id	| Int	| PK | AUTO_INCREMENT |	Mã người dùng |
| Email	| Varchar(225)	| |	NOT NULL	| Email định danh đăng nhập (Max 150 ký tự) |
| PasswordHash |	Nvarchar(225) |	|	NOT NULL	| Mật khẩu đã mã hóa Hash (Max 255 ký tự)  |
| FullName	| Nvarchar(100)	| |	NULL	| Họ và tên hiển thị (Max 100 ký tự) |
| Phone	| Varchar(20)	| |	NULL	| Số điện thoại liên hệ (Max 20 ký tự) |
| Address	| Nvarchar(225)	|	| NULL	| Địa chỉ nhận hàng mặc định |
| Role |	Varchar(20)	| |	NOT NULL,DEFAULT `'customer'`	| Vai trò (`'customer'`, `'admin'`) |
| IsActive	| BOOLEAN | |		DEFAULT “true”	 | Trạng thái hoạt động tài khoản |
| IsDeleted	| BOOLEAN	| |	DEFAULT `false`	| Đánh dấu xóa mềm (Soft delete) |
| CreatedAt	| TIMESTAMP	|	| DEFAULT `CURRENT_TIMESTAMP	| Thời gian tạo tài khoản |


### 2.2. Bảng `Categories` (Danh mục sách)
Quản lý các thể loại / danh mục phân loại sách.
| Tên Cột | Kiểu dữ liệu | Khóa | Ràng buộc / Giá trị mặc định | Mô tả chi tiết |
| :--- | :--- | :--- | :--- | :--- |
| `Id` | `Int` | `PK` | `AUTO_INCREMENT` | Mã danh mục |
| `Name` | `Nvarchar(100)` | | `UNIQUE`, `NOT NULL` | Tên danh mục sách (Max 100 ký tự) |
| `Description` | `Nvarchar(500)` | | `NULL` | Mô tả chi tiết danh mục |
| `IsDeleted` | `BOOLEAN` | | `DEFAULT false` | Đánh dấu xóa mềm |
| `CreatedAt` | `TIMESTAMP` | | `DEFAULT CURRENT_TIMESTAMP` | Thời gian tạo danh mục |

### 2.3. Bảng `Products` (Sách / Sản phẩm)
Quản lý thông tin chi tiết từng đầu sách được niêm yết bán.
| Tên Cột | Kiểu dữ liệu | Khóa | Ràng buộc / Giá trị mặc định | Mô tả chi tiết |
| :--- | :--- | :--- | :--- | :--- |
| `Id` | `Int` | `PK` | `AUTO_INCREMENT` | Mã sản phẩm |
| `CategoryId` | `Int` | `FK` | `NOT NULL`, Tham chiếu `Categories(Id)` | Mã danh mục thuộc về |
| `Name` | `Nvarchar(200)` | | `NULL` | Tên sách (Max 200 ký tự) |
| `Author` | `Nvarchar(100)` | | `NOT NULL` | Tên tác giả |
| `Publisher` | `Nvarchar(100)` | | `NULL` | Tên nhà xuất bản |
| `Price` | `DECIMAL(18,2)` | | `NOT NULL`, **CHECK (`Price` $\ge 0$)** | Giá niêm yết ($\ge 0$) |
| `Stock` | `Int` | | `NOT NULL`, **CHECK (`Stock` $\ge 0$)** | Số lượng tồn kho ($\ge 0$) |
| `ImageUrl` | `VARCHAR(255)` | | `NULL` | Đường dẫn ảnh bìa sách |
| `IsActive` | `BOOLEAN` | | `DEFAULT true` | Trạng thái cho phép kinh doanh |
| `IsDeleted` | `BOOLEAN` | | `DEFAULT false` | Đánh dấu xóa mềm |
| `CreatedAt` | `TIMESTAMP` | | `DEFAULT CURRENT_TIMESTAMP` | Thời gian tạo sản phẩm |
### 2.4. Bảng `Orders` (Đơn hàng)
Lưu thông tin giao dịch đặt hàng của khách hàng (Thanh toán COD).
| Tên Cột | Kiểu dữ liệu | Khóa | Ràng buộc / Giá trị mặc định | Mô tả chi tiết |
| :--- | :--- | :--- | :--- | :--- |
| `Id` | `Int` | `PK` | `AUTO_INCREMENT` | Mã đơn hàng |
| `UserId` | `Int` | `FK` | `NOT NULL`, Tham chiếu `Users(Id)` | Khách hàng thực hiện đặt |
| `CustomerName` | `Nvarchar(100)` | | `NOT NULL` | Tên người nhận tại thời điểm đặt |
| `Phone` | `Varchar(20)` | | `NOT NULL` | SĐT người nhận tại thời điểm đặt |
| `Address` | `Nvarchar(255)` | | `NOT NULL` | Địa chỉ giao hàng chốt đơn |
| `Note` | `Nvarchar(255)` | | `NULL` | Ghi chú đơn hàng từ khách |
| `TotalAmount` | `Decimal(18,2)` | | `NOT NULL`, **CHECK (`TotalAmount` $\ge 0$)** | Tổng tiền đơn hàng |
| `Status` | `Varchar(30)` | | `NOT NULL`, `DEFAULT 'pending'` | Trạng thái: `pending`, `processing`, `shipping`, `completed`, `cancelled` |
| `CreateAt` | `TIMESTAMP` | | `DEFAULT CURRENT_TIMESTAMP` | Thời điểm đặt hàng |

### 2.5. Bảng `OrderItems` (Chi tiết đơn hàng)
Lưu trữ danh sách từng mặt hàng trong đơn hàng (Quan hệ n-n giữa `Orders` và `Products`).
| Tên Cột | Kiểu dữ liệu | Khóa | Ràng buộc / Giá trị mặc định | Mô tả chi tiết |
| :--- | :--- | :--- | :--- | :--- |
| `Id` | `Int` | `PK` | `AUTO_INCREMENT` | Mã dòng chi tiết |
| `OrderId` | `Int` | `FK` | `NOT NULL`, Tham chiếu `Orders(Id)` | Thuộc đơn hàng nào |
| `ProductId` | `Int` | `FK` | `NOT NULL`, Tham chiếu `Products(Id)` | Mã sản phẩm được mua |
| `Quantity` | `Int` | | `NOT NULL`, **CHECK (`Quantity` $\ge 1$)** | Số lượng mua (Tối thiểu là $1$) |
| `Price` | `DECIMAL(18,2)` | | `NOT NULL`, **CHECK (`Price` $\ge 0$)** | Giá bán **tại thời điểm mua** |
| `CreatedAt` | `TIMESTAMP` | | `DEFAULT CURRENT_TIMESTAMP` | Thời gian tạo chi tiết đơn hàng |

### 2.6. Bảng `CartItems` (Giỏ hàng)
Lưu thông tin sản phẩm tạm thời trong giỏ hàng của từng khách hàng.
| Tên Cột | Kiểu dữ liệu | Khóa | Ràng buộc / Giá trị mặc định | Mô tả chi tiết |
| :--- | :--- | :--- | :--- | :--- |
| `Id` | `Int` | `PK` | `AUTO_INCREMENT` | Mã dòng giỏ hàng |
| `UserId` | `Int` | `FK` | `NOT NULL`, Tham chiếu `Users(Id)` | Chủ sở hữu giỏ hàng |
| `ProductId` | `Int` | `FK` | `NOT NULL`, Tham chiếu `Products(Id)` | Sản phẩm trong giỏ |
| `Quantity` | `Int` | | `NOT NULL`, **CHECK (`Quantity` $\ge 1$)** | Số lượng chọn (Tối thiểu là $1$) |
| `Price` | `DECIMAL(18,2)` | | `NOT NULL`, **CHECK (`Price` $\ge 0$)** | Giá bán **tại thời điểm mua** |
| `CreatedAt` | `TIMESTAMP` | | `DEFAULT CURRENT_TIMESTAMP` | Thời điểm thêm vào giỏ |
* **Ràng buộc Composite Unique:** `UNIQUE(UserId, ProductId)` — Đảm bảo mỗi sản phẩm chỉ xuất hiện 1 lần trong giỏ hàng của một người dùng (cộng dồn số lượng nếu thêm lại).

---

## 3. Chỉ mục Tối ưu hóa Truy vấn (Indexes Optimization)

Để tối ưu hiệu năng hệ thống khi lượng dữ liệu tăng lớn, các Chỉ mục (Indexes) sau được khởi tạo:

1. **`idx_products_name`**: Tối ưu truy vấn tìm kiếm sản phẩm theo tên trên thanh tìm kiếm.
   ```sql
   CREATE INDEX idx_products_name ON Products(Name);
   ```
2. **`idx_products_category`**: Tối ưu lọc danh sách sản phẩm theo từng danh mục.
   ```sql
   CREATE INDEX idx_products_category ON Products(CategoryId);
   ```
3. **`idx_orders_user_status`**: Tối ưu truy vấn danh sách lịch sử đơn hàng của khách hàng theo trạng thái đơn (ví dụ: Xem các đơn *Đang giao* của tôi).
   ```sql
   CREATE INDEX idx_orders_user_status ON Orders(UserId, Status);
   ```

---

## 4. Lập luận Thiết kế Hệ thống (AI Discussion Log)

### Câu hỏi / Vấn đề:
> *Vì sao trong bảng `OrderItems` phải lưu thuộc tính `Price` (giá tại thời điểm mua), trong khi có thể `JOIN` qua `ProductId` để lấy `Price` từ bảng `Products`?*

### Lập luận giải trình:
1. **Tính chính xác về Lịch sử & Kế toán (Historical Data Integrity):** Giá sản phẩm trong bảng `Products` luôn thay đổi theo thời gian (tăng giá do lạm phát, giảm giá khuyến mãi, thay đổi từ NXB). Nếu không lưu giá tại thời điểm mua trong `OrderItems`, khi `Products.Price` thay đổi, toàn bộ giá trị các đơn hàng trong quá khứ sẽ bị tính toán sai lệch, hỏng báo cáo doanh thu.
2. **Tính ràng buộc của Giao dịch Mua bán (Immutability of Sale Contract):** Đơn hàng mang tính chất pháp lý của một hợp đồng chốt giá. Số tiền ghi trên `OrderItems.Price` đảm bảo đóng băng (freeze) giá trị giao dịch tại thời điểm khách bấm "Đặt hàng", giữ đúng cam kết giá trị hóa đơn với khách hàng kể cả khi sản phẩm gốc thay đổi giá niêm yết sau đó.
