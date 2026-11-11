# Đăc tả Use Case
## I. Đăng Nhập:
| Use Case ID | TM_04a|
| --- | --- |
| Tên <br>Use Case  | Đăng Nhập - Login|
| Tác nhân  | Khách vãng lai. <br>Khách hàng <br>Quản trị viên.  |
| Điều kiện <br>tiên quyết  | Khách hàng có tài khoản.|
| Luồng chính  | 1. Người dùng vào trang đăng nhập. <br>2. Hệ thống hiển thị giao diện  và form đăng nhập. <br>3. Người dùng nhập tài khoản, mật khẩu và nhấn nút 'Đăng nhập'. <br>4. Hệ thống kiểm tra tài khoản. <br>5. Hệ thống chuyển trang theo vai trò của người dùng.|
| Luồng phụ  | 2a. Người dùng có tài khoản nhưng bị khóa, chọn đăng ký tạo tào khoản mói, sau đó quay lại trang đăng nhập.  |
| Luồng <br>ngoại lệ  | 4a. Hệ thống hiển thị thông báo lỗi do tài khoản/mật khẩu không hợp lệ hoặc tài khoản bị khóa, hê thống yêu cầu nhập lại.   |


## II. Đặt Hàng:
| Use Case ID | TM_06|
| --- | --- |
| Tên <br>Use Case  | Đặt Hàng (Orders) |
| Tác nhân  | Khách hàng |
| Điều kiện <br>tiên quyết  | Khách hàng Đã đăng nhập thành công và có vai trò 'customer'. <br> Gỏi hàng phải có ít nhất 1 sản phẩm còn tồn kho.|
| Luồng chính  | 1. Khách hàng vào giỏ hàng, hệ thống hiển thị danh sách giỏ hàng, chọn sản phẩm muốn mua và nhấn 'Đặt hàng'. <br> 2. Hệ thống hiển thị thông tin người nhận, danh sách sản phẩm, phí vận chuyển, tồng tiền. <br> 3. Khách hàng nhập địa chỉ nhận hàng và số điện thoại liên hệ. <br> 4. Khách hàng lựa chọn phương thức thanh toán ( thanh toán khi nhận hàng hoặc thanh toán online). <br> 5.Khách hàng Nhấn nút 'Xác nhận đơn hàng'.  <br> 6. Hệ thống kiểm tra hàng tồn kho các sản phẩm trong đơn hàng. <br> 7. Hệ thống tạo ra đơn hàng mới, trừ số lượng đã mua sản phẩm vào tồn kho, xóa các sản phẩm đã đặt hàng ra khỏi giỏ hàng. Hệ thống hiển thị thông tin đơn hàng đã đặt thành công, có trạng thái đơn hàng 'chờ xác nhận'.  |
| Luồng phụ  | 2a. Khách hàng chọn hoặc nhập mã giảm giá hợp lệ, hệ thống kiểm tra điều kiện áp dụng và tự động tính toán lại tổng số tiền. <br> 6a. Nếu chọn phương thức thanh toán online chuyển sang trang thanh toán và có đủ hàng tồn, sau  khi hoàn thành thanh toán hệ thống sang bước 7 luồng chính.  <br> 7a. Sau khi đặt hàng thành công đơn hàng đang ở trạng thái 'chờ xác nhận', nhấn 'hủy đơn hàng' để hủy đơn hàng, hệ thống cập nhật lại số lượng tồn kho. <br> |
| Luồng <br>ngoại lệ| 3a. Khách hàng nhập sai định dạng số điện thoại hoặc không nhập địa chỉ nhận hàng, hệ thống báo lỗi và yêu cầu nhập lại. <br>6b. Sản phẩm hết hàng hoặc không đủ hàng tồn kho, hệ thống trả về thông báo sản phẩm hết hàng hoặc không đủ hàng tồn kho, hệ thống yêu cầu khách hàng cập nhật lại sản số lượng sản phẩm trong giỏ hàng.|

## III. Quản Lý Sản Phẩm:
| Use Case ID | TM_12|
| --- | --- |
| Tên <br>Use Case  | Quản lý sản phẩm |
| Tác nhân  | Quản trị viên |
| Điều kiện <br>tiên quyết  | Người dùng đã đăng nhập thành công và có vai trò 'admin'. <br>Sản phẩm thuộc về danh mục đã tồn tại trong cơ sở dữ liệu. |
| Luồng chính  | 1.Người dùng vào trang quản trị. <br>2.Hiển thị giao diện trang quản trị, chọn vào chức năng quản lý sản phẩm. <br>3.Hiển thị danh sách sản phẩm, thanh tìm kiếm, bộ lọc theo danh mục và các nút tương tác thêm, sửa, xóa (xóa mềm). <br> 4.Người dùng chọn các chức năng tương tác. <br> - Thêm: Nhấn nút 'Thêm'/'Add'/'Create'/'New', hệ thống hiển thị form nhập, người dùng nhập thông tin theo from yêu cầu, nhấn nút 'submit'/'lưu'/'save' để tạo sản phẩm mới. <br> - Sửa: Nhấn nút 'Edit'/'Fix' trong dòng ghi hiển thị sản phẩm để sửa thông tin của sản phẩm, hệ thống hiển thị from chứa thông tin sản phẩm, người dùng chỉnh sửa thông tin theo mong muốn, nhấn nút 'Cập nhật'/'Update' gửi yêu cầu. <br> - Xóa: xóa mềm, chọn nút 'Delete'/'Xóa' để ẩn sản phẩm đã ngừng kinh doanh, hiển thị hộp thoại xác nhận, chọn nút xác nhận để gửi yêu cầu.  <br>5.Hệ thống kiểm tra hợp lệ của dữ liệu. <br>6. Hệ thống lưu những thay đổi vào cơ sở dử liệu, hiển thị thông báo tương tác thành công và cập nhật lại danh sách sản phẩm.     |
| Luồng phụ  |3a.Người dùng nhập từ khóa tìm kiếm hoặc lọc sản phẩm theo danh mục, hệ thống hiển thị danh sách sản phẩm theo yêu cầu. <br>4b. Người dùng chọn nút hủy bỏ thao tác đang chọn, hệ thống đóng from hoặc hộp thoại thông báo, quay lại danh sách sản phẩm và không thay đổi dữ liệu.  |
| Luồng <br>ngoại lệ  |4a. Dữ liệu nhập không hợp lệ hoặc trùng lặp, hệ thống hiện thị thông báo lỗi, yêu cầu người dùng sửa thông tin sai. <br>|

