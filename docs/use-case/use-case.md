# Đăc tả Use Case
(*) a,b,...: luồng phụ của dòng (bước).
vd: 
- 2a. : luồng phụ a của dòng (bước) số 2.

(*) E: luồng ngoại lệ.
vd:
- 4-E: luồng ngoại lệ của dòng (bước) 4.
- 3-E: luồng ngoại lệ của dòng (bước) 3.
## I. Đăng Nhập:
| Use Case ID | TM_04a|
| --- | --- |
| Tên <br>Use Case  | Đăng Nhập - Login|
| Tác nhân  | Khách vãng lai. <br>Khách hàng <br>Quản trị viên.  |
| Điều kiện <br>tiên quyết  | Khách hàng có tài khoản.|
| Luồng chính  | 1. Người dùng vào trang đăng nhập. <br>2. Hệ thống hiển thị giao diện  và form đăng nhập. <br>3. Người dùng nhập tài khoản, mật khẩu và nhấn nút 'Đăng nhập'. <br>4. Hệ thống kiểm tra tài khoản. <br>5. Hệ thống chuyển trang theo vai trò của người dùng.|
| Luồng phụ  | 2a. Người dùng có tài khoản nhưng bị khóa, chọn đăng ký tạo tào khoản mói, sau đó quay lại trang đăng nhập.  |
| Luồng <br>ngoại lệ  | 4-E. Hệ thống hiển thị thông báo lỗi do tài khoản/mật khẩu không hợp lệ hoặc tài khoản bị khóa, hê thống yêu cầu nhập lại. |



## II. Đặt Hàng:
| Use Case ID | TM_06|
| --- | --- |
| Tên <br>Use Case  | Đặt Hàng |
| Tác nhân  | Khách hàng |
| Điều kiện <br>tiên quyết  | Khách hàng Đã đăng nhập thành công và có vai trò 'customer'. <br> Giỏ hàng phải có ít nhất 1 sản phẩm.|
| Luồng chính  | 1. Khách hàng vào giỏ hàng, hệ thống hiển thị danh sách giỏ hàng, chọn sản phẩm muốn mua và nhấn 'Đặt hàng'. <br>2. Hệ thống kiểm tra hàng tồn kho các sản phẩm trong đơn hàng. <br>3. Hệ thống hiển thị danh sách sản phẩm, phí vận chuyển, tồng tiền và thông tin người nhận mặc định (Khách hàng), người dùng có thể thay đổi thông tin người nhận. <br> 4.Khách hàng lựa chọn phương thức thanh toán, mặc định chọn thanh toán khi nhận hàng (có thể chọn thanh toán online) và nhấn nút 'Xác nhận đơn hàng'.  <br>5. Hệ thống tạo ra đơn hàng và các chi tiết đơn hàng. <br>6. Hệ thống trừ số lượng đã mua sản phẩm vào tồn kho, xóa các sản phẩm đã đặt hàng ra khỏi giỏ hàng. <br>7.Hệ thống hiển thị thông tin đơn hàng đã đặt thành công, có trạng thái đơn hàng 'chờ xác nhận'.|
| Luồng phụ  | 3a.Sửa thông tin người nhận: có thể sửa thông tin người nhận nếu khách hàng đặt hàng không phải người nhận. <br>3b. Áp dụng mã giảm giá <br>- Khách hàng chọn hoặc nhập mã giảm giá hợp lệ. <br>- Hệ thống kiểm tra điều kiện áp dụng và cập nhật tổng số tiền. <br>4a.Thanh toán online: Nếu chọn phương thức thanh toán online, hệ thống chuyển sang trang thanh toán onile, khi thanh toán thành công hệ thống tiếp tục tạo đơn hàng. |
| Luồng <br>ngoại lệ| 2-E. Sản phẩm hết hàng hoặc không đủ hàng tồn kho, hệ thống trả về thông báo sản phẩm hết hàng hoặc só lượng tồn kho hiện tại, hệ thống yêu cầu khách hàng cập nhật số lượng hoặc khách hàng hủy thao tác không đặt hàng. <br>3a-E.Khi sửa thông tin người nhận: Khách hàng nhập sai định dạng số điện thoại hoặc không nhập địa chỉ nhận hàng, hệ thống báo lỗi và yêu cầu nhập lại. <br>3b-E. Mã giảm giá không hợp lệ, tổng số tiền không thay đổi. <br>4-E. Thanh toán online thất bại: hệ thống thanh toán trả về lỗi, khách hàng có thể thanh toán lại hoặc đổi phương thức thanh toán để hoặc hủy thao tác hiện tại không tạo đơn hàng. |

## III. Quản Lý Sản Phẩm:
| Use Case ID | TM_12|
| --- | --- |
| Tên <br>Use Case  | Quản lý sản phẩm |
| Tác nhân  | Quản trị viên |
| Điều kiện <br>tiên quyết  | Người dùng đã đăng nhập thành công và có vai trò 'admin'. <br>Sản phẩm thuộc về danh mục đã tồn tại trong cơ sở dữ liệu. |
| Luồng chính  | 1.Người dùng vào trang quản trị. <br>2.Hiển thị giao diện trang quản trị, chọn vào chức năng quản lý sản phẩm. <br>3.Hiển thị danh sách sản phẩm, thanh tìm kiếm, bộ lọc theo danh mục và các nút tương tác thêm, sửa, xóa (xóa mềm). <br> 4.Người dùng chọn các chức năng tương tác. <br> - Thêm: Nhấn nút 'Thêm'/'Add'/'Create'/'New', hệ thống hiển thị form nhập, người dùng nhập thông tin theo from yêu cầu, nhấn nút 'submit'/'lưu'/'save' để tạo sản phẩm mới. <br> - Sửa: Nhấn nút 'Edit'/'Fix' trong dòng ghi hiển thị sản phẩm để sửa thông tin của sản phẩm, hệ thống hiển thị from chứa thông tin sản phẩm, người dùng chỉnh sửa thông tin theo mong muốn, nhấn nút 'Cập nhật'/'Update' gửi yêu cầu. <br> - Xóa: xóa mềm, chọn nút 'Delete'/'Xóa' để ẩn sản phẩm đã ngừng kinh doanh, hiển thị hộp thoại xác nhận, chọn nút xác nhận để gửi yêu cầu.  <br>5.Hệ thống kiểm tra hợp lệ của dữ liệu. <br>6. Hệ thống lưu những thay đổi vào cơ sở dử liệu, hiển thị thông báo tương tác thành công và cập nhật lại danh sách sản phẩm.     |
| Luồng phụ  |3a.Người dùng nhập từ khóa tìm kiếm hoặc lọc sản phẩm theo danh mục, hệ thống hiển thị danh sách sản phẩm theo yêu cầu. <br>4b. Người dùng chọn nút hủy bỏ thao tác đang chọn, hệ thống đóng from hoặc hộp thoại thông báo, quay lại danh sách sản phẩm và không thay đổi dữ liệu.  |
| Luồng <br>ngoại lệ  |4-E. Dữ liệu nhập không hợp lệ hoặc trùng lặp, hệ thống hiện thị thông báo lỗi, yêu cầu người dùng sửa thông tin sai. <br>|

