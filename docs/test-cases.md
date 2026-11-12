# BẢNG MẪU TEST CASE DỰ ÁN THƯƠNG MẠI ĐIỆN TỬ

## Chức năng: TM-05 - Quản lý Giỏ hàng

| Test Case ID | Mã Chức Năng | Tên Kịch Bản Kiểm Thử | Các Bước Thực Hiện | Dữ Liệu Đầu Vào | Kết Quả Mong Đợi | Kết Quả Thực Tế | Trạng Thái |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-TM05-01** | TM-05 | Thêm sản phẩm vào giỏ | 1. Nhấn vào sản phẩm bất kỳ<br>2. Nhấn nút "Thêm vào giỏ" | Sản phẩm A, Số lượng: 1 | Sản phẩm xuất hiện trong giỏ, số lượng hiển thị trên icon giỏ hàng tăng lên 1 | Đúng như mong đợi | PASS |
| **TC-TM05-02** | TM-05 | Tăng/giảm số lượng sản phẩm | 1. Mở trang giỏ hàng<br>2. Bấm nút dấu (+) hoặc (-) tại sản phẩm | Tăng số lượng từ 1 lên 2 | Thành tiền của sản phẩm và tổng tiền đơn hàng tự động cập nhật lại | Đúng như mong đợi | PASS |
| **TC-TM05-03** | TM-05 | Xóa sản phẩm khỏi giỏ hàng | 1. Mở trang giỏ hàng<br>2. Bấm biểu tượng "Xóa" tại dòng sản phẩm | Chọn sản phẩm B | Sản phẩm B biến mất khỏi giỏ, tổng tiền được tính lại | Đúng như mong đợi | PASS |
| **TC-TM05-04** | TM-05 | Nhập số lượng âm/không hợp lệ | 1. Mở trang giỏ hàng<br>2. Nhập trực tiếp số lượng là -5 hoặc 0 | Số lượng: -5 | Hệ thống báo lỗi "Số lượng phải lớn hơn 0" hoặc tự về 1 | Đúng như mong đợi | PASS |
| **TC-TM05-05** | TM-05 | Thêm sản phẩm vượt quá tồn kho | 1. Chọn sản phẩm có tồn kho = 3<br>2. Nhập số lượng 10 và bấm "Thêm" | Số lượng: 10 | Báo lỗi "Rất tiếc, chỉ còn 3 sản phẩm trong kho" | Đúng như mong đợi | PASS |

## Danh sách Test Case – TM-04: Đăng ký tài khoản

| ID | Mã chức năng | Bước thực hiện | Dữ liệu | Kết quả mong đợi | Kết quả thực tế |
| --- | --- | --- | --- | --- | --- |
| TC-TM04-01 | TM-04 | 1. Truy cập trang Đăng ký.<br>2. Nhập đầy đủ thông tin hợp lệ.<br>3. Nhấn "Đăng ký". | Email: `user1@gmail.com`, Mật khẩu: `Abc@123456` | Đăng ký thành công, tự động đăng nhập hoặc chuyển hướng đến trang Đăng nhập. Mật khẩu trong CSDL được băm an toàn. | Pass |
| TC-TM04-02 | TM-04 | 1. Nhập email đã tồn tại trong hệ thống.<br>2. Nhấn "Đăng ký". | Email đã có: `user1@gmail.com` | Hệ thống báo lỗi bằng tiếng Việt: "Email này đã được sử dụng". | Pass |
| TC-TM04-03 | TM-04 | 1. Để trống các trường thông tin bắt buộc.<br>2. Nhấn "Đăng ký". | Để trống Email / Mật khẩu | Hiển thị thông báo lỗi yêu cầu nhập đầy đủ thông tin tại các trường tương ứng. | Pass |
| TC-TM04-04 | TM-04 | 1. Nhập mật khẩu không đủ độ dài hoặc sai định dạng.<br>2. Nhấn "Đăng ký". | Mật khẩu: `123` | Hệ thống báo lỗi định dạng mật khẩu không đủ độ an toàn. | Pass |