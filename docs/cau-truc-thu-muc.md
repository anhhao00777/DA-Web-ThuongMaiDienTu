# CẤU TRÚC THƯ MỤC DỰ ÁN (EcoWebApp)

Tài liệu này mô tả tổ chức cây thư mục mã nguồn và tài liệu của dự án **Website Thương Mại Điện Tử (Bán sách)** nhằm giúp các thành viên dễ dàng tra cứu, phát triển và bảo trì hệ thống.

## 1. Sơ đồ cây thư mục tổng quát

```text
DA-Web-ThuongMaiDienTu/
├── .github/                  # Cấu hình quy trình làm việc trên GitHub (PR template, workflows)
├── Areas/                    # Phân vùng chức năng độc lập (khu vực quản trị Admin)
├── bin/                      # Thư mục chứa file biên dịch nhị phân (tự sinh khi build, không đẩy lên Git)
├── Controllers/              # Xử lý request từ người dùng và điều hướng logic
├── Data/                     # DbContext, cấu hình kết nối CSDL và dữ liệu mẫu (Seed)
├── docs/                     # Toàn bộ tài liệu phân tích, thiết kế và quản lý dự án
│   ├── ai_logs/              # Nhật ký sử dụng AI của 5 thành viên (TV01 - TV05)
│   ├── database/             # Sơ đồ ERD và tài liệu đặc tả các bảng CSDL
│   ├── meetings/             # Biên bản họp nhóm định kỳ
│   ├── wireframe/            # Bản vẽ phác thảo giao diện các màn hình
│   ├── architecture.png      # Sơ đồ kiến trúc tổng quan của hệ thống
│   ├── cau-truc-thu-muc.md   # Tài liệu mô tả cấu trúc thư mục dự án (file này)
│   ├── de-cuong.md           # Đề cương tổng quan dự án
│   ├── git-rules.md          # Quy tắc đặt tên nhánh, commit và quy trình tạo PR
│   └── test-cases.md         # Danh sách kịch bản kiểm thử chức năng
├── Migrations/               # Lịch sử các bản cập nhật cấu trúc bảng CSDL (EF Core)
├── Models/                   # Các lớp thực thể (Entities) và ViewModels
├── obj/                      # Thư mục chứa file trung gian khi biên dịch (tự sinh, không đẩy lên Git)
├── Properties/               # Cấu hình khởi chạy dự án (launchSettings.json)
├── ViewComponents/           # Các thành phần giao diện tái sử dụng độc lập
├── Views/                    # Giao diện hiển thị HTML/Razor (theo từng Controller và Shared)
├── wwwroot/                  # Tài nguyên tĩnh (CSS, JS, hình ảnh sản phẩm, thư viện Bootstrap)
├── .gitattributes            # Cấu hình xử lý định dạng dòng và file cho Git
├── .gitignore                # Danh sách các file/thư mục bỏ qua không đẩy lên Git (bin, obj, appsettings.json...)
├── appsettings.json.example  # File mẫu cấu hình chuỗi kết nối CSDL để thành viên tự tạo appsettings.json
├── EcoWebApp.csproj          # File cấu hình thư viện và gói NuGet của dự án
├── EcoWebApp.slnx            # File Solution quản lý tổng thể dự án trong Visual Studio
├── Program.cs                # Điểm khởi chạy ứng dụng, đăng ký Services và Middleware
└── README.md                 # Hướng dẫn cài đặt, chạy migration/seed và thông tin tài khoản demo