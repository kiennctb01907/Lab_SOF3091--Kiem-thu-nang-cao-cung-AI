# Câu trả lời của Copilot

Chép lại chữ hiện trên khung Copilot Chat, theo đúng thứ tự. Khối lệnh lồng nhau làm vỡ khung Markdown, nên cây thư mục bị dồn thành một dòng như bên dưới. Ảnh chụp khung chat: `screenshots/lab8_E2_copilot_tra_loi.png` và `screenshots/lab8_E3_copilot_lenh_loc.png`.

````text
# Lab1_KiemThuAI

Framework kiểm thử tự động cho trang saucedemo.com sử dụng NUnit, Selenium WebDriver và Page Object Model.

## 🛠️ Công Nghệ

- **Framework**: NUnit
- **Driver Web**: Selenium WebDriver
- **.NET**: .NET 10
- **Ngôn ngữ**: C#
- **CI/CD**: GitHub Actions
- **Pattern**: Page Object Model (POM)

## ✨ Tính Năng

- ✅ Kiểm thử tự động theo Page Object Model
- ✅ Chạy test song song theo fixture
- ✅ Đọc cấu hình trình duyệt từ `appsettings.json`
- ✅ Đọc dữ liệu test từ file JSON
- ✅ Ghi nhật ký (logging) chi tiết
- ✅ Chụp ảnh khi test rớt
- ✅ Chạy tự động trên GitHub Actions

## 📁 Cấu Trúc Thư Mục

FirstTests/ ├── Pages/              # Page Object classes ├── Tests/              # Test cases ├── Core/               # Base classes (BaseTest, BasePage) ├── Config/             # appsettings.json (cấu hình trình duyệt) ├── Data/               # Dữ liệu test (JSON) ├── Utilities/          # Hàm tiện ích (logging, screenshot, ...) └── FirstTests.csproj   # Project file

## 🚀 Cách Chạy

### Cục bộ

Chạy tất cả test
dotnet test
Chạy test theo fixture (song song)
dotnet test --configuration Release
Chạy test cụ thể
dotnet test --filter "TestName~LoginTest"

### CI/CD (GitHub Actions)
Test chạy tự động khi push hoặc tạo Pull Request. Kết quả build và logs được lưu trong GitHub Actions workflow.

## 📌 Cài Đặt Nhanh

1. Clone repository:

git clone https://github.com/kiennctb01907/Lab_SOF3091--Kiem-thu-nang-cao-cung-AI.git

2. Mở solution trong Visual Studio 2026

3. Restore NuGet packages:

dotnet restore

4. Cấu hình trình duyệt trong `Config/appsettings.json`

5. Chạy test:

dotnet test
````
