# CẤU TRÚC THƯ MỤC DỰ ÁN (EcoWebApp)

Tài liệu này mô tả tổ chức cây thư mục mã nguồn và tài liệu của dự án **Website Thương Mại Điện Tử (Bán sách)** nhằm giúp các thành viên dễ dàng tra cứu, phát triển và bảo trì hệ thống[cite: 5].

## 1. Sơ đồ cây thư mục tổng quát

```text
DA-Web-ThuongMaiDienTu/
├── .github/                  # Cấu hình quy trình làm việc trên GitHub (PR template, workflows)
├── Areas/                    # Phân vùng chức năng độc lập (ví dụ: khu vực quản trị Admin)
├── bin/                      # Thư mục chứa file biên dịch nhị phân (tự sinh khi build, không đẩy lên Git)
├── Controllers/              # Xử lý request từ người dùng và điều hướng logic
├── Data/                     # DbContext, cấu hình kết nối CSDL và dữ liệu mẫu (Seed)
├── docs/                     # Toàn bộ tài liệu phân tích, thiết kế và quản lý dự án[cite: 5, 9]
│   ├── ai_logs/              # Nhật ký sử dụng AI của 5 thành viên (TV01 - TV05)[cite: 4, 7]
│   ├── database/             # Sơ đồ ERD và tài liệu đặc tả các bảng CSDL[cite: 7]
│   ├── meetings/             # Biên bản họp nhóm định kỳ[cite: 4]
│   ├── wireframe/            # Bản vẽ phác thảo giao diện các màn hình
│   ├── cau-truc-thu-muc.md   # Tài liệu mô tả cấu trúc thư mục dự án (file này)[cite: 7]
│   ├── de-cuong.md           # Đề cương tổng quan dự án
│   ├── git-rules.md          # Quy tắc đặt tên nhánh, commit và quy trình tạo PR
│   ├── moc-1.md              # Tài liệu tổng hợp báo cáo Mốc 1[cite: 6]
│   └── test-cases.md         # Danh sách kịch bản kiểm thử chức năng[cite: 2]
├── Migrations/               # Lịch sử các bản cập nhật cấu trúc bảng CSDL (EF Core)
├── Models/                   # Các lớp thực thể (Entities) và ViewModels[cite: 9]
├── obj/                      # Thư mục chứa file trung gian khi biên dịch (tự sinh, không đẩy lên Git)[cite: 9]
├── Properties/               # Cấu hình khởi chạy dự án (launchSettings.json)[cite: 9]
├── ViewComponents/           # Các thành phần giao diện tái sử dụng độc lập[cite: 9]
├── Views/                    # Giao diện hiển thị HTML/Razor (theo từng Controller và Shared)[cite: 9]
├── wwwroot/                  # Tài nguyên tĩnh (CSS, JS, hình ảnh sản phẩm, thư viện Bootstrap)[cite: 9]
├── .gitattributes            # Cấu hình xử lý định dạng dòng và file cho Git[cite: 9]
├── .gitignore                # Danh sách các file/thư mục bỏ qua không đẩy lên Git (bin, obj, appsettings.json...)[cite: 9]
├── appsettings.json.example  # File mẫu cấu hình chuỗi kết nối CSDL để thành viên tự tạo appsettings.json[cite: 9]
├── EcoWebApp.csproj          # File cấu hình thư viện và gói NuGet của dự án[cite: 9]
├── EcoWebApp.slnx            # File Solution quản lý tổng thể dự án trong Visual Studio[cite: 9]
├── Program.cs                # Điểm khởi chạy ứng dụng, đăng ký Services và Middleware[cite: 9]
└── README.md                 # Hướng dẫn cài đặt, chạy migration/seed và thông tin tài khoản demo