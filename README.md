[![tests](https://github.com/kiennctb01907/Lab_SOF3091--Kiem-thu-nang-cao-cung-AI/actions/workflows/tests.yml/badge.svg?branch=main)](https://github.com/kiennctb01907/Lab_SOF3091--Kiem-thu-nang-cao-cung-AI/actions/workflows/tests.yml)

# Kiểm thử tự động saucedemo.com

Bộ test giao diện cho trang bán hàng [saucedemo.com](https://www.saucedemo.com/), viết bằng C#, NUnit và Selenium theo Page Object Model, tự chạy trên GitHub Actions. Đây là dự án tổng kết môn SOF3091.

![Test Explorer: 20/20 ca của bộ tổng kết đều xanh](screenshots/lab8_B1_chay_lan_3.png)

## Công nghệ

| Dùng để | Công cụ |
|---|---|
| Ngôn ngữ | C#, .NET 10 |
| Chạy test | NUnit 4.3.2, Visual Studio 2026 (Test Explorer) |
| Điều khiển trình duyệt | Selenium WebDriver 4.52 (Selenium Manager tự tải driver) |
| Báo cáo | file trx, đổi sang HTML bằng `trxlog2html` |
| CI | GitHub Actions, máy ảo Ubuntu, Chrome headless |

## Cấu trúc thư mục

```
.github/workflows/tests.yml   chạy test khi push và khi có Pull Request vào main
FirstTests/
├── Config/      appsettings.json (URL, trình duyệt, thời gian chờ) và lớp đọc cấu hình
├── Core/        BaseTest (mở/đóng trình duyệt, ghi log, chụp ảnh khi rớt), DriverFactory, ParallelSettings
├── Data/        testdata.json, users.json và lớp đọc dữ liệu
├── Pages/       BasePage (tìm phần tử kèm chờ) và các Page Object
├── Tests/       các ca kiểm thử, chỉ kế thừa BaseTest, không tự tạo driver
└── Utilities/   Log, ScreenshotHelper
docs/            báo cáo từng lab, phần thẩm định AI, hướng dẫn cài đặt
screenshots/     ảnh minh chứng
```

## Cách chạy

Cần có [.NET SDK 10](https://dotnet.microsoft.com/download), Git và Google Chrome.

**Bằng dòng lệnh**

```
git clone https://github.com/kiennctb01907/Lab_SOF3091--Kiem-thu-nang-cao-cung-AI.git
cd Lab_SOF3091--Kiem-thu-nang-cao-cung-AI
dotnet test --filter "TestCategory=TongKet"
```

Lệnh trên chạy 20 ca của bộ tổng kết. Bỏ phần `--filter` để chạy tất cả 41 ca.

**Bằng Visual Studio**

1. **Git > Clone Repository**, dán link repo rồi mở `Lab1_KiemThuAI.sln`.
2. **Build > Build Solution**, sau đó mở **Test > Test Explorer**.
3. Gõ `Trait:TongKet` vào ô Search, rồi bấm **Run All Tests In View**.

Muốn nhìn thấy trình duyệt thì đổi `"Headless": true` thành `false` trong `FirstTests/Config/appsettings.json`. Khóa `Browser` nhận `Chrome`, `Edge` hoặc `Firefox`. Nhóm đã chạy thật với Chrome và Edge, chưa chạy thử Firefox.

**Xuất báo cáo HTML**

```
dotnet test --filter "TestCategory=TongKet" --logger "trx;LogFileName=ketqua.trx" --results-directory ./ketqua
dotnet tool restore
dotnet trxlog2html -i ketqua/ketqua.trx -o ketqua/ketqua.html
```

## Bộ 20 ca tổng kết

| Nhóm | Số ca | Nội dung |
|---|---|---|
| Đăng nhập, sản phẩm | 3 | đăng nhập đúng, tài khoản bị khóa, danh sách có đủ 6 sản phẩm kèm tên và giá |
| Sắp xếp | 1 | sắp xếp giá tăng dần |
| Giỏ hàng, đặt hàng | 12 | thêm, xem, xóa, mua tiếp, hủy, bỏ trống Last Name, đặt hàng trọn luồng, tính tổng tiền và thuế với 3 bộ dữ liệu |
| Thông tin giao hàng | 4 | bỏ trống Postal Code, Postal Code 1 ký tự, bỏ trống cả 3 ô, đóng thông báo lỗi rồi nhập lại |

Bộ này chạy 3 lần liên tiếp trên Visual Studio, cả 3 lần đều 20/20 xanh (47,1s, 46,8s và 50,9s). Toàn bộ 41 ca cũng xanh 3 lần liên tiếp. Trước đó có một ca rớt ngẫu nhiên, nguyên nhân và cách sửa ghi ở [PR #27](https://github.com/kiennctb01907/Lab_SOF3091--Kiem-thu-nang-cao-cung-AI/pull/27). Bản mẫu: [báo cáo HTML](docs/lab8_ketqua.html), [nhật ký](docs/lab8_nhatky.log).

![Báo cáo HTML: 20 passed, 0 failed](screenshots/lab8_B3_bao_cao_html.png)

## CI

Workflow [`tests.yml`](.github/workflows/tests.yml) build bản Release rồi chạy 36 ca với 2 luồng. Nhóm `TheInternet` (5 ca) chỉ chạy trên máy cá nhân, vì trang the-internet.herokuapp.com hay phản hồi chậm. Báo cáo trx, nhật ký và ảnh lúc rớt được lưu trong artifact `ketqua-test`.

Để kiểm tra CI có bắt được lỗi không, nhóm cố ý sửa sai một số tiền trong [PR #25](https://github.com/kiennctb01907/Lab_SOF3091--Kiem-thu-nang-cao-cung-AI/pull/25). CI báo đỏ, sửa lại thì xanh và lúc đó mới merge.

![Actions: xanh, đỏ rồi xanh lại](screenshots/lab8_D6_workflow_xanh.png)

## Tài liệu

- [Phần thẩm định AI của Lab 8](docs/lab8_ai/THAM_DINH_AI.md)
- [Prompt sinh ca test](docs/lab7_ai/A_prompt.md) và [bảng giữ/bỏ/sửa](docs/lab7_ai/B_tham_dinh.md)
- [Báo cáo Lab 1 đến Lab 7](docs/BAO_CAO_CAC_LAB.md)
- [Danh sách ảnh minh chứng](screenshots/README.md)

Tài khoản `standard_user` / `secret_sauce` trong file dữ liệu là tài khoản thử, saucedemo để công khai ngay trên trang đăng nhập. Repo không chứa mật khẩu cá nhân, token hay khóa API.
