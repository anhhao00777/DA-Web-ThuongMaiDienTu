# Đề cương đồ án – Nhóm [số nhóm]

> Mẫu đề cương 1 trang, nộp ở tiết 5 buổi 1 để giảng viên duyệt. Thay mọi chỗ trong `[...]`, xóa các dòng ghi chú bắt đầu bằng `>` trước khi commit.

## 1. Thông tin chung

| Mục | Nội dung |
| --- | --- |
| Đề tài | [Thương mại điện tử] |
| Tên sản phẩm | [Website bán sách BookStore] |
| Lớp, nhóm | [CD CNTT24WebD] – Nhóm [CHPNT] |
| Repository | [https://github.com/anhhao00777/DA-Web-ThuongMaiDienTu] (Private, đã mời GV) |
| Board Trello | [https://trello.com/b/LPZWjSQn/da-web-thuongmaidientu] (đã mời GV) |
| Ngày lập | [11/9/2026] |

## 2. Thành viên và vai trò

| Mã | Họ tên | MSSV | Vai trò | Email | Phụ trách chính |
| --- | --- | --- | --- | --- | --- |
| TV1 | [Nguyễn Văn Chung] | [0306241349] | LE – Leader (trưởng nhóm) | [0306241349@caothang.edu.vn] | Quản lý dự án, Trello, [mã chức năng] |
| TV2 | [Võ Thi Thanh Phương] | [0306241389] | BE 1 – Backend 1 | [0306241389@caothang.edu.vn] | Xác thực nghiệp vụ chính, [mã] |
| TV3 | [Lê Anh Hào] | [0306241360] | FE – Frontend | [0306241360@caothang.edu.vn] | Giao diện người dùng, [mã] |
| TV4 | [Bùi Lê Ngọc Ngân] | [0306241380] | BE 2 – Backend 2 (CSDL) | [0306241380@caothang.edu.vn] | ERD, migration, quản trị, [mã] |
| TV5 | [Lê Minh Thành] | [0306241407] | GT – Git & Tester | [0306241407@caothang.edu.vn] | Quy tắc Git, review PR, kiểm thử, [mã] |

## 3. Công nghệ

| Thành phần | Lựa chọn | Lý do chọn |
| --- | --- | --- |
| Backend | [ASP.NET Core MVC ]|
| Frontend | [ Razor] |
| Cơ sở dữ liệu | [ SQL Server ] |
| Kiến trúc | Controller – Service – Repository | Tách nghiệp vụ, dễ viết unit test |
| Công cụ | Git/GitHub, Trello, [VS Code],VS Studio [AI: ChatGPT/Claude/Copilot/Gemini] | |

## 4. Phạm vi chức năng

Bắt buộc (Must) – mã theo đặc tả đề tài:

| Mã | Chức năng | Người phụ trách |
| --- | --- | --- |
| [XX-01] | [...] | [TV...] |
| [XX-02] | [...] | [TV...] |
| ... | ... | ... |

Cộng điểm (Could), làm khi còn thời gian: [XX-.., XX-..]

Ngoài phạm vi (không làm): [thanh toán thật, ứng dụng di động, ...]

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
