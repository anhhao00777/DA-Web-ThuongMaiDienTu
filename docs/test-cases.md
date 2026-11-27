Dưới đây là bảng **24 Test Case (Phụ lục C)** đã được sắp xếp lại theo đúng thứ tự 12 chức năng chuẩn (`TC-01` đến `TC-12`) giống hệt **Bảng 7.1** bạn vừa gửi (mỗi chức năng chia thành 2 kịch bản `.1` và `.2` để khớp tuyệt đối từ Chương 7 xuống Phụ lục C và Slide 9):

### Tài Liệu Kiểm Thử Thủ Công (Phụ lục C) – 24 Kịch Bản Theo Đúng Thứ Tự Bảng 7.1

#### 1. Trang chủ & Danh mục (`TC-01`)

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| --- | --- | --- | --- | --- | --- |
| **TC-01.1** | Hiển thị trang chủ & danh mục đang hoạt động | 1. Truy cập `/` bằng trình duyệt.<br>

<br>2. Quan sát menu danh mục, banner và danh sách sản phẩm nổi bật/mới nhất. | Hiển thị đầy đủ 6 danh mục `Active`, hình ảnh bìa sách, giá bán (`VNĐ`) và bố cục chuẩn. | Hiển thị đúng bố cục, danh mục hoạt động và giá bán định dạng `VNĐ`. | **PASS** |
| **TC-01.2** | Ẩn danh mục đã xóa mềm khỏi trang chủ | 1. Vào Admin ẩn danh mục `hihi` (`IsDeleted = true`).<br>

<br>2. Quay lại trang chủ `/` và tải lại trang. | Danh mục `hihi` và các sách thuộc danh mục bị ẩn không xuất hiện ngoài trang chủ. | Danh mục đã xóa mềm được lọc ẩn hoàn toàn khỏi giao diện khách hàng. | **PASS** |

#### 2. Tìm kiếm & Lọc sách (`TC-02`)

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| --- | --- | --- | --- | --- | --- |
| **TC-02.1** | Tìm kiếm & lọc theo từ khóa, danh mục, khoảng giá | 1. Nhập từ khóa tên sách vào ô tìm kiếm tại `/Home/ViewMore`.<br>

<br>2. Chọn danh mục và khoảng giá rồi bấm tìm. | Trả về đúng danh sách sách thỏa mãn đồng thời các điều kiện lọc. | Hệ thống trả về chính xác các đầu sách khớp từ khóa, danh mục và khoảng giá. | **PASS** |
| **TC-02.2** | Tìm kiếm với từ khóa không tồn tại | 1. Nhập chuỗi ký tự ngẫu nhiên (`xyz123abc`) vào thanh tìm kiếm và nhấn Enter. | Không văng lỗi hệ thống; hiển thị thông báo không tìm thấy sản phẩm phù hợp. | Hiển thị thông báo danh sách trống thân thiện, không phát sinh lỗi. | **PASS** |

#### 3. Xem chi tiết sản phẩm (`TC-03`)

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| --- | --- | --- | --- | --- | --- |
| **TC-03.1** | Xem chi tiết sản phẩm hợp lệ | 1. Bấm vào một cuốn sách bất kỳ từ trang chủ (`/Product/{id}`).<br>

<br>2. Kiểm tra thông tin chi tiết hiển thị. | Hiển thị đầy đủ tên sách, tác giả, NXB, mô tả, giá bán, số lượng tồn kho và nút *Thêm vào giỏ*. | Hiển thị đầy đủ và chính xác thông tin sách theo cơ sở dữ liệu. | **PASS** |
| **TC-03.2** | Truy cập ID sản phẩm không tồn tại hoặc đã ẩn | 1. Nhập trực tiếp URL `/Product/99999` trên thanh địa chỉ.<br>

<br>2. Nhấn Enter. | Hệ thống xử lý an toàn, trả về trang `404 Not Found`, không lộ stack trace. | Trả về mã lỗi `404 Not Found` đúng quy chuẩn. | **PASS** |

#### 4. Đăng ký & Đăng nhập (`TC-04`)

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| --- | --- | --- | --- | --- | --- |
| **TC-04.1** | Đăng ký tài khoản mới & kiểm tra validation | 1. Truy cập `/Auth/Register`, thử nhập email trùng hoặc mật khẩu yếu.<br>

<br>2. Nhập đầy đủ thông tin hợp lệ và bấm Đăng ký. | Chặn dữ liệu sai; tạo tài khoản hợp lệ thành công vào bảng `AspNetUsers` và gán role mặc định. | Chặn lỗi validation chuẩn xác và tạo tài khoản mới thành công. | **PASS** |
| **TC-04.2** | Đăng nhập theo vai trò (`User` / `Admin`) & Đăng xuất | 1. Đăng nhập tài khoản `User` và tài khoản `Admin` tại `/Auth/Login`.<br>

<br>2. Kiểm tra điều hướng và bấm `Logout`. | Điều hướng đúng vai trò (`/` với `User` và `/Admin` với `Admin`); hủy phiên khi `Logout`. | Điều hướng đúng vai trò và đăng xuất an toàn trên cả hai giao diện. | **PASS** |

#### 5. Giỏ hàng (`TC-05`)

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| --- | --- | --- | --- | --- | --- |
| **TC-05.1** | Thêm sách vào giỏ, tăng/giảm số lượng & xóa sản phẩm | 1. Thêm 2 sản phẩm vào giỏ hàng.<br>

<br>2. Vào `/Cart`, tăng/giảm số lượng và xóa 1 sản phẩm. | Tự động tính lại thành tiền từng dòng và tổng tiền đơn hàng chính xác. | Tính toán số lượng và tổng tiền chính xác theo thời gian thực. | **PASS** |
| **TC-05.2** | Kiểm tra ràng buộc số lượng dưới 1 & vượt tồn kho (`Stock`) | 1. Nhập số lượng nhỏ hơn 1 hoặc lớn hơn cột `Stock` hiện có của sản phẩm.<br>

<br>2. Bấm thêm/cập nhật giỏ hàng. | Chặn thao tác đặt vượt quá tồn kho thực tế và không cho nhập số lượng dưới 1. | Chặn thành công cả hai trường hợp nhập sai số lượng. | **PASS** |

#### 6. Đặt hàng (`TC-06`)

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| --- | --- | --- | --- | --- | --- |
| **TC-06.1** | Đặt hàng COD thành công với thông tin hợp lệ | 1. Từ giỏ hàng có sản phẩm, vào `/Order/Checkout`.<br>

<br>2. Điền đầy đủ họ tên, SĐT, địa chỉ nhận hàng và bấm *Xác nhận đặt hàng*. | Tạo đơn hàng mới trạng thái `Pending` (*Chờ xác nhận*), trừ tồn kho sách và làm trống giỏ hàng. | Tạo đơn hàng thành công, lưu đúng thông tin, trừ tồn kho và làm trống giỏ. | **PASS** |
| **TC-06.2** | Đặt hàng khi bỏ trống thông tin bắt buộc | 1. Tại trang `/Order/Checkout`, xóa trống ô địa chỉ hoặc số điện thoại.<br>

<br>2. Bấm *Xác nhận đặt hàng*. | Không tạo đơn hàng; báo lỗi yêu cầu nhập đầy đủ thông tin nhận hàng. | Form validation chặn lại và hiển thị thông báo lỗi tại các trường bị trống. | **PASS** |

#### 7. Đơn hàng của tôi (`TC-07`)

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| --- | --- | --- | --- | --- | --- |
| **TC-07.1** | Xem danh sách, chi tiết đơn hàng & Hủy đơn `Pending` | 1. Vào `/Order/MyOrders`, kiểm tra danh sách đơn và bấm *Chi tiết*.<br>

<br>2. Bấm *Hủy đơn* ở một đơn đang `Pending` và xác nhận. | Hiển thị đúng chi tiết đơn; hủy đơn `Pending` chuyển sang trạng thái `Cancelled`. | Hiển thị đúng chi tiết và chuyển trạng thái sang `Cancelled` thành công. | **PASS** |
| **TC-07.2** | Kiểm tra nút hủy với đơn `Shipping` / `Completed` | 1. Kiểm tra các đơn hàng có trạng thái `Shipping` (*Đang giao*) hoặc `Completed` (*Hoàn thành*) tại `/Order/MyOrders`. | Ẩn nút *Hủy đơn* với các đơn đã xử lý và từ chối yêu cầu hủy trái phép. | Giao diện ẩn hoàn toàn nút *Hủy đơn* đối với các đơn khác `Pending`. | **PASS** |

#### 8. Hồ sơ cá nhân (`TC-08`)

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| --- | --- | --- | --- | --- | --- |
| **TC-08.1** | Cập nhật thông tin hồ sơ cá nhân hợp lệ | 1. Truy cập `/Account/Profile`.<br>

<br>2. Chỉnh sửa họ tên, số điện thoại, địa chỉ mặc định và bấm Lưu. | Lưu thông tin mới vào DB chính xác và hiển thị thông báo cập nhật thành công. | Dữ liệu được cập nhật chính xác và giữ nguyên sau khi tải lại trang. | **PASS** |
| **TC-08.2** | Nhập sai định dạng số điện thoại hoặc bỏ trống họ tên | 1. Xóa trống họ tên hoặc nhập chữ cái vào ô số điện thoại.<br>

<br>2. Bấm Lưu thay đổi. | Từ chối lưu và báo lỗi nếu bỏ trống họ tên hoặc nhập sai định dạng SĐT. | Hiển thị thông báo validation và không ghi đè dữ liệu sai vào DB. | **PASS** |

#### 9. Quản lý người dùng (`TC-09`)

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| --- | --- | --- | --- | --- | --- |
| **TC-09.1** | Hiển thị danh sách & tìm kiếm người dùng | 1. Admin truy cập `/Admin/UserManager`.<br>

<br>2. Nhập tên hoặc email vào ô tìm kiếm. | Hiển thị đầy đủ danh sách 7 tài khoản và lọc chính xác người dùng theo từ khóa. | Danh sách tài khoản và chức năng tìm kiếm hoạt động chính xác. | **PASS** |
| **TC-09.2** | Cập nhật phân quyền `Role` và trạng thái người dùng | 1. Bấm `Edit` tại một tài khoản người dùng.<br>

<br>2. Gán lại `Role` (`User`) / cập nhật trạng thái và bấm Lưu. | Cập nhật phân quyền và trạng thái người dùng thành công vào cơ sở dữ liệu. | Phân quyền `Role` và trạng thái tài khoản được cập nhật chính xác. | **PASS** |

#### 10. Quản lý danh mục (`TC-10`)

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| --- | --- | --- | --- | --- | --- |
| **TC-10.1** | Thêm mới & Chỉnh sửa danh mục (`Edit`) | 1. Vào `/Admin/CategoryManager`, thêm mới danh mục `hihi`.<br>

<br>2. Bấm `Edit` cập nhật tên/mô tả và lưu lại. | Thêm mới và cập nhật thông tin danh mục thành công, không phát sinh lỗi hệ thống. | Thêm mới chạy tốt; lỗi 500 ở chức năng `Edit` đã được khắc phục hoàn toàn. | **PASS** |
| **TC-10.2** | Xóa mềm (`Delete`) & Khôi phục (`Restore`) danh mục | 1. Bấm `Delete` để xóa mềm danh mục `hihi`.<br>

<br>2. Bấm `Restore` để khôi phục lại danh mục. | Chuyển trạng thái ẩn/hiện danh mục mượt mà, không làm lỗi các sách liên quan. | Thao tác xóa mềm và khôi phục hoạt động chính xác. | **PASS** |

#### 11. Quản lý sản phẩm (`TC-11`)

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| --- | --- | --- | --- | --- | --- |
| **TC-11.1** | Thêm mới, sửa giá & xóa mềm/khôi phục sản phẩm | 1. Vào `/Admin/ProductManager`, thêm sách *Clean Code* (kèm ảnh bìa).<br>

<br>2. Bấm `Edit` cập nhật giá, thao tác `Delete` (`Hidden`) và `Restore`. | Thêm, upload ảnh, sửa giá, ẩn/hiện sản phẩm chạy mượt mà. | Toàn bộ quy trình quản lý sản phẩm hoạt động chính xác. | **PASS** |
| **TC-11.2** | Kiểm tra phân quyền truy cập khu vực `/Admin` | 1. Đăng nhập bằng tài khoản `User` thường.<br>

<br>2. Gõ trực tiếp URL `/Admin/ProductManager` trên trình duyệt. | Chặn tài khoản `User` truy cập trái phép khu vực `/Admin` (chuyển hướng Access Denied / Login). | Chặn truy cập trái phép chính xác nhờ `[Authorize(Roles = "Admin")]`. | **PASS** |

#### 12. Quản lý đơn hàng (`TC-12`)

| Mã TC | Tên kịch bản | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| --- | --- | --- | --- | --- | --- |
| **TC-12.1** | Cập nhật trạng thái đơn hàng từ `Pending` _>`Completed` | 1. Admin truy cập `/Admin/OrderManager`.<br>

<br>2. Cập nhật trạng thái đơn lần lượt từ `Pending` -> `Shipping`-> `Completed`. | Trạng thái đơn cập nhật thành công theo đúng luồng quy định. | Cập nhật trạng thái đơn hàng chính xác, đúng quy tắc chuyển đổi. | **PASS** |
| **TC-12.2** | Đối chiếu đồng bộ trạng thái sang giao diện khách hàng | 1. Sau khi Admin đổi trạng thái đơn, mở trang `/Order/MyOrders` của khách hàng tương ứng.<br>

<br>2. Tải lại trang và kiểm tra. | Trạng thái đơn hàng đồng bộ hiển thị ngay lập tức giữa trang Admin và khách hàng. | Trạng thái đơn hàng hiển thị đồng bộ chính xác hai chiều. | **PASS** |
Tổng số lỗi (Bug) ghi nhận: 05 lỗi (BUG-01 đến BUG-05).
Danh sách chi tiết và phân loại mức độ nghiêm trọng:
Nghiêm trọng (Critical): 0 lỗi.
Cao (High): 01 lỗi (BUG-03: Chưa bật tính năng khóa/mở khóa tài khoản người dùng).
Trung bình (Medium): 03 lỗi (BUG-01: Lỗi nghiệp vụ kiểm tra ràng buộc dữ liệu;BUG-04: Trang quản trị Admin thiếu nút đăng xuất Logout BUG-05: Trang CategoryManager tại khu vực Admin bị lỗi nút chỉnh sửa Edit).
Thấp (Low): 01 lỗi (BU-02 Thiếu ghi chú cho phần mô tả Use Case).
Kết quả xử lý và khắc phục:
Đã khắc phục hoàn tất (Resolved/Closed): 05/05 lỗi — đạt tỷ lệ 100%