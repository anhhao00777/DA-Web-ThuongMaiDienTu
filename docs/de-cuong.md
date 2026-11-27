# Đề cương đồ án – Nhóm 7
## 1. Thông tin chung
| Mục | Nội dung |
| --- | --- |
| Đề tài | Thương mại điện tử|
| Tên sản phẩm | Website bán sách BookStore |
| Lớp, nhóm | CD CNTT 24WEBD – Nhóm 7 |
| Repository | https://github.com/anhhao00777/DA-Web-ThuongMaiDienTu/ (Private, đã mời GV) |
| Board Trello | https://trello.com/b//LPZWjSQn/da-web-thuongmaidientu      (đã mời GV) |
| Ngày lập | 09/11/2026 |

## 2. Thành viên và vai trò

| Mã | Họ tên | MSSV | Vai trò | Email | Phụ trách chính |
| --- | --- | --- | --- | --- | --- |
| TV1 | Nguyễn Văn Chung | 0305241349 | LE – Leader (trưởng nhóm) | 0306241349@caothang.edu.vn | Quản lý dự án, Trello, TM-08, TM-14  |
| TV2 | Võ Thi Thanh Phương | 0306241389 | BE 1 – Backend 1 | 0306241389@caothang.edu.vn | Xác thực, nghiệp vụ chính, TM-04, TM-06, TM-07 |
| TV3 | Lê Anh Hào | 0306241360 | FE – Frontend | 0306241360@caothang.edu.vn | Giao diện người dùng, TM-01, TM-02, TM-03, TM-12 |
| TV4 | Bùi Lê Ngọc Ngân | 0306241380 | BE 2 – Backend 2 (CSDL) | 0306241380@caothang.edu.vn | ERD, migration, quản trị, TM-11, TM-15 |
| TV5 | Lê Minh Thành | 0306241407 | GT – Git & Tester | 0306241407@caothang.edu.vn | Quy tắc Git, review PR, kiểm thử, TM-05, TM-13 |

## 3. Công nghệ

| Thành phần | Lựa chọn | Lý do chọn |
| --- | --- | --- |
| Backend | ASP.NET Core MVC | năng lực nhóm, tài liệu |
| Frontend |  Razor + Bootstrap | tài liệu, phù hợp năng lực nhóm |
| Cơ sở dữ liệu | SQL Server | Công nghệ kèm theo |
| Kiến trúc | Controller – Model – View | Tách nghiệp vụ, dễ viết unit test |
| Công cụ | Git/GitHub, Trello, VS Code, Visual 2026, AI: ChatGPT/Claude/Copilot/Google AI/Gemini/Cursor/Grok |Đã có kinh nghiệm sử dụng |

## 4. Phạm vi chức năng

Bắt buộc (Must) – mã theo đặc tả đề tài:

| Mã | Chức năng | Người phụ trách |
| --- | --- | --- |
| TM-01 | Trang chủ | TV3 |
| TM-02 | Tìm kiếm, lọc sản phẩm | TV3 |
| TM-03 | Xem chi tiết sản phẩm | TV3 |
| TM-04 | Đăng ký, đăng nhập | TV2 |
| TM-05 | Giỏ hàng | TV5 |
| TM-06 | Đặt hàng (COD) | TV2 |
| TM-07 | Đơn hàng của tôi | TV2 |
| TM-08 | Hồ sơ cá nhân | TV1 |
| TM-11 | Quản lý danh mục | TV4 |
| TM-12 | Quản lý sản phẩm | TV3 |
| TM-13 | Quản lý đơn hàng | TV5 |
| TM-14 | Quản lý người dùng | TV1 |
| TM-15 | Thống kê | TV4 |

Cộng điểm (Could), làm khi còn thời gian: TM-15 Thống kê; TM-16 Mã giảm giá.

Ngoài phạm vi (không làm):  nhiều người bán (marketplace), biến thể sản phẩm (size, màu), tích hợp đơn vị vận chuyển, hoàn tiền, chat với người bán, gợi ý sản phẩm.

## 5. Rủi ro và cách xử lý

| Rủi ro | Mức độ | Cách phòng tránh / xử lý |
| --- | --- | --- |
| [Thành viên chưa quen công nghệ đã chọn] | [Cao] | [Pair-programming tuần 1, dùng mẫu khung dự án chung] |
| [Xung đột Git khi nhiều người sửa cùng tệp] | [Trung bình] | [Nhánh nhỏ theo chức năng, pull `develop` mỗi ngày] |
| [Trễ tiến độ chức năng nghiệp vụ chính] | [Cao] | [Ưu tiên làm sớm ở sprint S2, có người dự phòng] |

## 6. Kế hoạch sprint

| Sprint | Thời gian | Mục tiêu |
| --- | --- | --- |
| S1 | Buổi 1 → Buổi 2 | Thiết kế (ERD, use case, wireframe), khung dự án, đăng ký/đăng nhập; tag `v0.1` |
| S2 – S3 | Buổi 2 → Buổi 4 | CRUD, tìm kiếm, nghiệp vụ chính; demo 70%; tag `v0.5` |
| S4 – S5 | Buổi 4 → Buổi 6 | Hoàn thiện, unit test, kiểm thử chéo, báo cáo; tag `v1.0` |

## 7. Duyệt đề cương

- Ý kiến giảng viên: [...]
- Kết quả: ☐ Duyệt  ☐ Duyệt có chỉnh sửa  ☐ Làm lại
