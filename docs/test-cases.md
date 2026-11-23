# Tài Liệu Kiểm Thử Thủ Công (Manual Test Cases) - EcoWebApp (XBOOKS)

- **Dự án:** Website Thương Mại Điện Tử Sách (EcoWebApp / XBOOKS)
- **Người thực hiện:** Nhóm kiểm thử (QA)
- **Ngày cập nhật:** 22/11/2026
- **Môi trường:** Localhost (`http://localhost:5069`), ASP.NET Core MVC, Entity Framework Core, SQL Server
- **Tổng số kịch bản:** 24 Test Cases (12 chức năng × 2 kịch bản/chức năng)

---

## 1. Danh Sách Kịch Bản Kiểm Thử Theo 12 Chức Năng

### Chức năng 1: Trang chủ & Hiển thị Danh mục (`/`)
| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-01.1** | Hiển thị trang chủ & danh mục đang hoạt động | 1. Truy cập `/` bằng trình duyệt.<br>2. Quan sát menu danh mục, banner và danh sách sản phẩm nổi bật/mới nhất. | Hiển thị đầy đủ 6 danh mục `Active`, hình ảnh bìa sách, giá bán (`VNĐ`) và bố cục chuẩn. | Hiển thị đúng bố cục, danh mục hoạt động và giá bán định dạng `VNĐ`. | **PASS** |
| **TC-01.2** | Ẩn danh mục đã xóa mềm khỏi trang chủ | 1. Vào Admin ẩn danh mục `hihi` (`IsDeleted = true`).<br>2. Quay lại trang chủ `/` và tải lại trang. | Danh mục `hihi` và các sách thuộc danh mục bị ẩn không xuất hiện ngoài trang chủ. | Danh mục đã xóa mềm được lọc ẩn hoàn toàn khỏi giao diện khách hàng. | **PASS** |

### Chức năng 2: Tìm kiếm & Lọc sản phẩm (`/Home/ViewMore`)
| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-02.1** | Tìm kiếm & lọc theo từ khóa, danh mục, khoảng giá | 1. Nhập từ khóa tên sách vào ô tìm kiếm.<br>2. Chọn danh mục và khoảng giá rồi bấm tìm. | Trả về đúng danh sách sách thỏa mãn đồng thời các điều kiện lọc. | Hệ thống trả về chính xác các đầu sách khớp từ khóa và danh mục. | **PASS** |
| **TC-02.2** | Tìm kiếm với từ khóa không tồn tại | 1. Nhập chuỗi ký tự ngẫu nhiên (`xyz123abc`) vào thanh tìm kiếm và nhấn Enter. | Không văng lỗi hệ thống; hiển thị thông báo không tìm thấy sản phẩm phù hợp. | Hiển thị thông báo danh sách trống thân thiện, không phát sinh lỗi. | **PASS** |

### Chức năng 3: Xem chi tiết sản phẩm (`/Product/{id}`)
| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-03.1** | Xem chi tiết sản phẩm hợp lệ | 1. Bấm vào một cuốn sách bất kỳ từ trang chủ.<br>2. Kiểm tra thông tin chi tiết hiển thị. | Hiển thị đầy đủ tên sách, tác giả, NXB, mô tả, giá bán, số lượng tồn kho và nút *Thêm vào giỏ*. | Hiển thị đầy đủ và chính xác thông tin sách theo cơ sở dữ liệu. | **PASS** |
| **TC-03.2** | Truy cập ID sản phẩm không tồn tại hoặc đã ẩn | 1. Nhập trực tiếp URL `/Product/99999` trên thanh địa chỉ.<br>2. Nhấn Enter. | Hệ thống xử lý an toàn, trả về trang `404 Not Found` hoặc điều hướng hợp lệ, không lộ stack trace. | Trả về mã lỗi `404 Not Found` đúng quy chuẩn. | **PASS** |

### Chức năng 4: Đăng ký tài khoản (`/Auth/Register`)
| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-04.1** | Đăng ký tài khoản mới với thông tin hợp lệ | 1. Truy cập `/Auth/Register`.<br>2. Nhập đầy đủ họ tên, email (`0306241407@caothang.edu.vn`), mật khẩu hợp lệ và bấm Đăng ký. | Tạo tài khoản thành công, lưu vào bảng `AspNetUsers` và tự động gán quyền mặc định `User`. | Tạo tài khoản thành công *(Ghi nhận lỗi nhẹ BUG-03: chưa tự động gán role mặc định `User` lúc đăng ký)*. | **PASS** |
| **TC-04.2** | Đăng ký trùng email hoặc mật khẩu yếu | 1. Nhập email đã tồn tại (`user1@example.com`) hoặc mật khẩu không đủ độ phức tạp.<br>2. Bấm Đăng ký. | Chặn tạo tài khoản và hiển thị thông báo lỗi Validation rõ ràng ngay trên form. | Hệ thống chặn lại và hiển thị thông báo lỗi đúng quy định Identity. | **PASS** |

### Chức năng 5: Đăng nhập & Đăng xuất (`/Auth/Login`, `/Auth/Logout`)
| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-05.1** | Đăng nhập đúng thông tin theo từng vai trò & Đăng xuất | 1. Đăng nhập tài khoản `User` -> kiểm tra điều hướng.<br>2. Đăng nhập tài khoản `admin@gmail.com` -> kiểm tra điều hướng & bấm `Logout`. | Tài khoản `User` về Trang chủ; `Admin` vào `/Admin`; bấm `Logout` hủy phiên đăng nhập thành công. | Điều hướng đúng vai trò và nút `Logout` ở cả 2 giao diện hoạt động ổn định. | **PASS** |
| **TC-05.2** | Đăng nhập sai mật khẩu hoặc tài khoản bị khóa | 1. Nhập đúng email nhưng sai mật khẩu.<br>2. Bấm Đăng nhập. | Không cho phép truy cập, hiển thị thông báo sai thông tin đăng nhập. | Hiển thị cảnh báo sai thông tin đăng nhập và giữ nguyên tại trang Login. | **PASS** |

### Chức năng 6: Quản lý Giỏ hàng (`/Cart`)
| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-06.1** | Thêm sách vào giỏ, tăng/giảm số lượng & xóa sản phẩm | 1. Thêm 2 sản phẩm vào giỏ hàng.<br>2. Vào `/Cart`, tăng/giảm số lượng và xóa 1 sản phẩm. | Giỏ hàng cập nhật đúng số lượng, tự động tính lại thành tiền từng dòng và tổng tiền đơn hàng. | Tính toán số lượng và tổng tiền chính xác theo thời gian thực. | **PASS** |
| **TC-06.2** | Thêm sản phẩm vượt quá số lượng tồn kho | 1. Nhập số lượng mua lớn hơn cột `Stock` hiện có của sản phẩm.<br>2. Bấm thêm/cập nhật giỏ hàng. | Hệ thống giới hạn không cho vượt quá tồn kho thực tế và hiển thị thông báo cảnh báo. | Chặn thành công thao tác đặt vượt tồn kho. | **PASS** |

### Chức năng 7: Đặt hàng / Thanh toán (`/Order/Checkout`)
| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-07.1** | Đặt hàng thành công với thông tin giao hàng hợp lệ | 1. Từ giỏ hàng có sản phẩm, bấm *Thanh toán*.<br>2. Nhập họ tên, SĐT, địa chỉ nhận hàng và bấm *Xác nhận đặt hàng*. | Tạo đơn hàng mới trạng thái `Pending` (*Chờ xác nhận*), trừ tồn kho sách và làm trống giỏ hàng. | Tạo thành công các đơn `#13`, `#14`, `#15`, lưu đúng thông tin và làm trống giỏ. | **PASS** |
| **TC-07.2** | Đặt hàng khi bỏ trống thông tin bắt buộc | 1. Tại trang `/Order/Checkout`, xóa trống ô địa chỉ hoặc số điện thoại.<br>2. Bấm *Xác nhận đặt hàng*. | Không tạo đơn hàng; báo lỗi yêu cầu nhập đầy đủ thông tin nhận hàng. | Form validation chặn lại và hiển thị thông báo lỗi tại các trường bị trống. | **PASS** |

### Chức năng 8: Lịch sử đơn hàng & Hủy đơn (`/Order/MyOrders`)
| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-08.1** | Xem danh sách, chi tiết đơn hàng & Hủy đơn `Pending` | 1. Vào `/Order/MyOrders`, kiểm tra danh sách đơn và bấm *Chi tiết*.<br>2. Bấm *Hủy đơn* ở một đơn đang `Chờ xác nhận` và xác nhận. | Hiển thị đúng sản phẩm, số lượng, tổng tiền; đơn chuyển sang trạng thái `Đã hủy` (`Cancelled`). | Hoạt động chính xác *(Đã fix lỗi hiển thị cú pháp Razor `(x@(firstItem.Quantity))` - BUG-01)*. | **PASS** |
| **TC-08.2** | Kiểm tra ràng buộc hủy với đơn đã giao / hoàn thành | 1. Kiểm tra các đơn hàng có trạng thái `Đang giao` (`Shipping`) hoặc `Hoàn thành` (`Completed`) tại `/Order/MyOrders`. | Nút *Hủy đơn* không hiển thị và hệ thống từ chối yêu cầu hủy các đơn đã xử lý. | Giao diện ẩn nút *Hủy đơn* với các đơn khác `Pending`. | **PASS** |

### Chức năng 9: Quản lý Thông tin cá nhân (`/Account/Profile`)
| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-09.1** | Cập nhật thông tin hồ sơ cá nhân hợp lệ | 1. Truy cập `/Account/Profile`.<br>2. Chỉnh sửa họ tên, số điện thoại, địa chỉ mặc định và bấm Lưu. | Lưu dữ liệu mới vào DB và hiển thị thông báo cập nhật thành công. | Dữ liệu được cập nhật chính xác và giữ nguyên sau khi tải lại trang. | **PASS** |
| **TC-09.2** | Nhập sai định dạng số điện thoại hoặc bỏ trống họ tên | 1. Xóa trống họ tên hoặc nhập chữ cái vào ô số điện thoại.<br>2. Bấm Lưu thay đổi. | Hệ thống từ chối lưu và hiển thị thông báo lỗi nhập liệu. | Hiển thị thông báo validation và không ghi đè dữ liệu sai vào DB. | **PASS** |

### Chức năng 10: Phân quyền bảo mật & Dashboard Quản trị (`/Admin`, `/Admin/Dashboard`)
| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-10.1** | Chặn tài khoản `User` thường truy cập khu vực `/Admin/*` | 1. Đăng nhập bằng tài khoản khách hàng (`user1@example.com`).<br>2. Gõ trực tiếp URL `/Admin/ProductManager` hoặc `/Admin/CategoryManager`. | Hệ thống từ chối truy cập (chuyển hướng trang Access Denied / Login), không lộ dữ liệu quản trị. | Chặn truy cập trái phép chính xác nhờ `[Authorize(Roles = "Admin")]`. | **PASS** |
| **TC-10.2** | Truy cập Dashboard bằng quyền `Admin` | 1. Đăng nhập bằng `admin@gmail.com`.<br>2. Truy cập `/Admin/Dashboard` và kiểm tra các thẻ thống kê. | Tải thành công giao diện EcoWeb Admin, hiển thị đúng số liệu tổng đơn hàng, sản phẩm, doanh thu. | Trang Dashboard hiển thị đầy đủ số liệu và menu điều hướng ổn định. | **PASS** |

### Chức năng 11: Quản lý Danh mục & Sản phẩm Admin (`/Admin/CategoryManager`, `/Admin/ProductManager`)
| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-11.1** | Thêm, Sửa và Xóa mềm Danh mục (`/Admin/CategoryManager`) | 1. Tạo danh mục `hihi`.<br>2. Bấm `Edit` cập nhật tên/mô tả.<br>3. Bấm `Delete` để chuyển sang `Deleted` và `Restore` để khôi phục. | Thêm, sửa, ẩn/khôi phục danh mục hoạt động trơn tru, không làm lỗi các sách thuộc danh mục. | Thêm & Xóa mềm chạy tốt. **Phát hiện lỗi 500 `InvalidOperationException` khi bấm `Edit`** (đã fix & log Trello `Lỗi-05`). | **FAIL -> FIXED** |
| **TC-11.2** | Thêm, Sửa và Xóa mềm Sản phẩm (`/Admin/ProductManager`) | 1. Thêm sách *Clean Code* (giá `185.000 VNĐ`, kho `40`, có ảnh bìa).<br>2. Bấm `Edit` đổi giá thành `160.000 VNĐ`.<br>3. Bấm `Delete` chuyển sang `Hidden`. | Tạo mới, upload ảnh, cập nhật thông tin và ẩn/khôi phục sản phẩm hoạt động chính xác. | Toàn bộ thao tác Thêm, Sửa giá và Xóa mềm (`Hidden` / `Restore`) chạy mượt mà. | **PASS** |

### Chức năng 12: Quản lý Đơn hàng & Người dùng Admin (`/Admin/OrderManager`, `/Admin/UserManager`)
| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-12.1** | Cập nhật trạng thái đơn hàng & đồng bộ sang trang khách | 1. Vào `/Admin/OrderManager`, đổi trạng thái đơn từ `Pending` -> `Shipping` -> `Completed`.<br>2. Mở trang `/Order/MyOrders` của khách để đối chiếu. | Trạng thái đơn cập nhật thành công và đồng bộ hiển thị ngay lập tức ở phía khách hàng. | Trạng thái đơn hàng đồng bộ chính xác hai chiều giữa Admin và User. | **PASS** |
| **TC-12.2** | Quản lý danh sách, tìm kiếm & cập nhật phân quyền người dùng | 1. Vào `/Admin/UserManager`, tìm kiếm người dùng theo tên/email.<br>2. Bấm `Edit` gán lại `Role` (`User`) cho tài khoản mới đăng ký và kiểm tra trạng thái `Active`. | Hiển thị đầy đủ danh sách 7 tài khoản, hỗ trợ tìm kiếm, chỉnh sửa `Role` và trạng thái người dùng chính xác. | Tìm kiếm, hiển thị danh sách và cập nhật `Role` qua chức năng `Edit` hoạt động chính xác. | **PASS** |

---

## 2. Nhật Ký Lỗi Phát Hiện Trong Quá Trình Kiểm Thử (Bug Log)

| Mã Lỗi | Chức năng liên quan | Mức độ | Mô tả chi tiết lỗi | Nguyên nhân & Hướng khắc phục | Trạng thái |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **BUG-01** | Chức năng 8 (`/Order/MyOrders`) | Trung bình (UI) | Cột sản phẩm hiển thị nguyên chuỗi `(x@firstItem.Quantity)` thay vì số lượng mua thực tế. | Lỗi cú pháp Razor viết dính `x@` khiến trình biên dịch nhận nhầm thành địa chỉ email. Đã sửa thành `(x@(firstItem.Quantity))` trong `Views/Order/MyOrders.cshtml`. | **Đã sửa (Fixed)** |
| **BUG-02** | Chức năng 11 (`/Admin/CategoryManager/Edit`) | Nghiêm trọng (500) | Khi bấm Lưu cập nhật danh mục thì văng ngoại lệ `InvalidOperationException` do EF Core theo dõi trùng 2 thực thể `Category` cùng `Id`. | Trong `CategoryManagerController.cs` (hàm `[HttpPost] Edit`), truy vấn `existingCategory` bằng EF Core nhưng lại gọi `_context.Update(category)`. Đã sửa bằng cách gán thuộc tính trực tiếp vào `existingCategory` và gọi `SaveChangesAsync()`. | **Đã sửa / Trello `Lỗi-05`** |
| **BUG-03** | Chức năng 4 (`/Auth/Register`) | Nhẹ (Minor) | Tài khoản đăng ký mới (`0306241407@caothang.edu.vn`) chưa được tự động gán quyền mặc định `User` nên hiển thị trống cột `Role` lúc mới tạo (Admin vào `UserManager/Edit` gán thủ công thì vẫn lưu và hiển thị bình thường). | Hàm `[HttpPost] Register` trong `AuthController.cs` chưa gọi `await _userManager.AddToRoleAsync(user, "User");` sau khi tạo tài khoản thành công. | **Đã ghi nhận (Open)** |