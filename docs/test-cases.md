# BẢNG MẪU TEST CASE DỰ ÁN THƯƠNG MẠI ĐIỆN TỬ

## Chức năng: TM-05 - Quản lý Giỏ hàng

| Test Case ID | Mã Chức Năng | Tên Kịch Bản Kiểm Thử | Các Bước Thực Hiện | Dữ Liệu Đầu Vào | Kết Quả Mong Đợi | Kết Quả Thực Tế | Trạng Thái |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-TM05-01** | TM-05 | Thêm sản phẩm vào giỏ | 1. Nhấn vào sản phẩm bất kỳ<br>2. Nhấn nút "Thêm vào giỏ" | Sản phẩm A, Số lượng: 1 | Sản phẩm xuất hiện trong giỏ, số lượng hiển thị trên icon giỏ hàng tăng lên 1 | Đúng như mong đợi | PASS |
| **TC-TM05-02** | TM-05 | Tăng/giảm số lượng sản phẩm | 1. Mở trang giỏ hàng<br>2. Bấm nút dấu (+) hoặc (-) tại sản phẩm | Tăng số lượng từ 1 lên 2 | Thành tiền của sản phẩm và tổng tiền đơn hàng tự động cập nhật lại | Đúng như mong đợi | PASS |
| **TC-TM05-03** | TM-05 | Xóa sản phẩm khỏi giỏ hàng | 1. Mở trang giỏ hàng<br>2. Bấm biểu tượng "Xóa" tại dòng sản phẩm | Chọn sản phẩm B | Sản phẩm B biến mất khỏi giỏ, tổng tiền được tính lại | Đúng như mong đợi | PASS |
| **TC-TM05-04** | TM-05 | Nhập số lượng âm/không hợp lệ | 1. Mở trang giỏ hàng<br>2. Nhập trực tiếp số lượng là -5 hoặc 0 | Số lượng: -5 | Hệ thống báo lỗi "Số lượng phải lớn hơn 0" hoặc tự về 1 | Đúng như mong đợi | PASS |
| **TC-TM05-05** | TM-05 | Thêm sản phẩm vượt quá tồn kho | 1. Chọn sản phẩm có tồn kho = 3<br>2. Nhập số lượng 10 và bấm "Thêm" | Số lượng: 10 | Báo lỗi "Rất tiếc, chỉ còn 3 sản phẩm trong kho" | Đúng như mong đợi | PASS |