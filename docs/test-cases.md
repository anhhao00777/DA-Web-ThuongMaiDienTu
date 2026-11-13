# BẢNG MẪU TEST CASE DỰ ÁN THƯƠNG MẠI ĐIỆN TỬ

## Chức năng: TM-04 - Đăng ký, Đăng nhập & Phân quyền

| Test Case ID | Mã Chức Năng | Tên Kịch Bản Kiểm Thử | Các Bước Thực Hiện | Dữ Liệu Đầu Vào | Kết Quả Mong Đợi | Kết Quả Thực Tế | Trạng Thái |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-TM04-01** | TM-04 | Đăng ký tài khoản thành công với thông tin hợp lệ | 1. Truy cập trang Đăng ký (`/Account/Register`)<br>2. Nhập đầy đủ thông tin hợp lệ<br>3. Nhấn nút "Đăng ký" | Họ tên: `Nguyễn Văn A`<br>Email: `user1@gmail.com`<br>Mật khẩu: `Abc@123456` | Đăng ký thành công, chuyển hướng đến trang Đăng nhập (hoặc tự động đăng nhập). Mật khẩu trong CSDL được băm (Hash) an toàn | Đúng như mong đợi | PASS |
| **TC-TM04-02** | TM-04 | Đăng ký thất bại khi trùng Email đã tồn tại | 1. Truy cập trang Đăng ký<br>2. Nhập email đã tồn tại trong hệ thống<br>3. Nhấn nút "Đăng ký" | Email đã có: `user1@gmail.com`<br>Mật khẩu: `Abc@123456` | Hệ thống từ chối tạo tài khoản và báo lỗi tiếng Việt: *"Email này đã được sử dụng"* | Đúng như mong đợi | PASS |
| **TC-TM04-03** | TM-04 | Đăng ký thất bại khi bỏ trống trường bắt buộc | 1. Truy cập trang Đăng ký<br>2. Để trống các trường thông tin bắt buộc<br>3. Nhấn nút "Đăng ký" | Để trống Họ tên / Email / Mật khẩu | Hiển thị thông báo lỗi validation yêu cầu nhập đầy đủ thông tin tại các trường tương ứng | Đúng như mong đợi | PASS |
| **TC-TM04-04** | TM-04 | Đăng ký thất bại khi mật khẩu không đủ độ an toàn | 1. Truy cập trang Đăng ký<br>2. Nhập mật khẩu quá ngắn hoặc sai định dạng<br>3. Nhấn nút "Đăng ký" | Email: `user2@gmail.com`<br>Mật khẩu: `123` | Hệ thống báo lỗi định dạng mật khẩu không đủ độ dài/độ an toàn | Đúng như mong đợi | PASS |
| **TC-TM04-05** | TM-04 | Đăng nhập thành công với tài khoản hợp lệ | 1. Truy cập trang Đăng nhập (`/Account/Login`)<br>2. Nhập đúng Email và Mật khẩu<br>3. Nhấn nút "Đăng nhập" | Email: `user@demo.com`<br>Mật khẩu: `User@123` | Đăng nhập thành công, tạo phiên đăng nhập và chuyển hướng về trang chủ `/` | Đúng như mong đợi | PASS |
| **TC-TM04-06** | TM-04 | Đăng nhập thất bại khi sai mật khẩu | 1. Truy cập trang Đăng nhập<br>2. Nhập đúng Email nhưng sai Mật khẩu<br>3. Nhấn nút "Đăng nhập" | Email: `user@demo.com`<br>Mật khẩu: `SaiMatKhau@123` | Từ chối đăng nhập và hiển thị thông báo *"Email hoặc mật khẩu không chính xác"* | Đúng như mong đợi | PASS |
| **TC-TM04-07** | TM-04 | Chặn truy cập trái phép vào `/admin` với tài khoản Khách hàng | 1. Đăng nhập bằng tài khoản có vai trò Khách hàng (`Customer`)<br>2. Nhập trực tiếp đường dẫn `/admin` lên thanh địa chỉ | Tài khoản: `user@demo.com` (`Role = Customer`) | Hệ thống chặn truy cập (trả về trang AccessDenied / lỗi 403) | Đúng như mong đợi | PASS |
| **TC-TM04-08** | TM-04 | Đăng xuất khỏi hệ thống | 1. Đang ở trạng thái đã đăng nhập<br>2. Nhấn nút "Đăng xuất" trên thanh điều hướng | Phiên đăng nhập hiện tại | Xóa phiên đăng nhập (Cookie/Session) và quay về trạng thái khách vãng lai | Đúng như mong đợi | PASS |

---

## Chức năng: TM-05 - Quản lý Giỏ hàng

| Test Case ID | Mã Chức Năng | Tên Kịch Bản Kiểm Thử | Các Bước Thực Hiện | Dữ Liệu Đầu Vào | Kết Quả Mong Đợi | Kết Quả Thực Tế | Trạng Thái |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-TM05-01** | TM-05 | Thêm sản phẩm vào giỏ | 1. Nhấn vào sản phẩm bất kỳ<br>2. Nhấn nút "Thêm vào giỏ" | Sản phẩm A, Số lượng: 1 | Sản phẩm xuất hiện trong giỏ, số lượng hiển thị trên icon giỏ hàng tăng lên 1 | | |
| **TC-TM05-02** | TM-05 | Tăng/giảm số lượng sản phẩm | 1. Mở trang giỏ hàng<br>2. Bấm nút dấu (+) hoặc (-) tại sản phẩm | Tăng số lượng từ 1 lên 2 | Thành tiền của sản phẩm và tổng tiền đơn hàng tự động cập nhật lại | | |
| **TC-TM05-03** | TM-05 | Xóa sản phẩm khỏi giỏ hàng | 1. Mở trang giỏ hàng<br>2. Bấm biểu tượng "Xóa" tại dòng sản phẩm | Chọn sản phẩm B | Sản phẩm B biến mất khỏi giỏ, tổng tiền được tính lại | | |
| **TC-TM05-04** | TM-05 | Nhập số lượng âm/không hợp lệ | 1. Mở trang giỏ hàng<br>2. Nhập trực tiếp số lượng là -5 hoặc 0 | Số lượng: -5 | Hệ thống báo lỗi "Số lượng phải lớn hơn 0" hoặc tự về 1 | | |
| **TC-TM05-05** | TM-05 | Thêm sản phẩm vượt quá tồn kho | 1. Chọn sản phẩm có tồn kho = 3<br>2. Nhập số lượng 10 và bấm "Thêm" | Số lượng: 10 | Báo lỗi "Rất tiếc, chỉ còn 3 sản phẩm trong kho" | | |