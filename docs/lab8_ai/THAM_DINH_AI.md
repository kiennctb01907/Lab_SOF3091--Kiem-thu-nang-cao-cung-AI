# Lab 8 - Thẩm định AI

## Đã nhờ AI việc gì

| Việc | Cách kiểm tra |
|---|---|
| Viết nháp README: hỏi GitHub Copilot Chat trong Visual Studio, chế độ Ask, mô hình Claude Haiku 4.5 ([prompt](readme_prompt.md), [câu trả lời](readme_copilot_tra_loi.md)) | Đối chiếu từng ý với code, chạy thử từng lệnh |
| Hỗ trợ tách dữ liệu test ra JSON, soạn `tests.yml`, tìm lỗi test chập chờn và soạn tài liệu (Claude) | Chạy lại 41 ca trên Test Explorer, xem kết quả CI, làm theo README trên thư mục trống |
| Sinh ca test giỏ hàng (Lab 7) | [Prompt](../lab7_ai/A_prompt.md), [bảng giữ/bỏ/sửa](../lab7_ai/B_tham_dinh.md): giữ 9 ca, sửa 3 ca, bỏ 4 ca |

## README của Copilot, xét theo 3 điểm của đề

**1. Có bịa tính năng không?** Mục "Tính năng" không bịa, vì toàn lấy lại từ prompt. Nhưng phần cấu trúc thư mục sai một chỗ:

| Copilot viết | Thực tế |
|---|---|
| `Core/` chứa `BaseTest, BasePage` | `BasePage` nằm ở `Pages/BasePage.cs`, trong `Core/` không có file này |

**2. Lệnh có đúng không?** Có 2 chỗ sai và 1 chỗ thiếu bước:

| Copilot viết | Khi chạy thử | README hiện tại |
|---|---|---|
| `dotnet test --filter "TestName~LoginTest"` | Không chạy ca nào (`total: 0`) nhưng vẫn báo `succeeded`. `TestName` không phải thuộc tính lọc dùng được ở đây, đổi thành `FullyQualifiedName~LoginTests` thì chạy đủ 12 ca | Lọc bằng `TestCategory=TongKet`, chạy đúng 20 ca |
| "Chạy test theo fixture (song song)": `dotnet test --configuration Release` | `Release` chỉ đổi cấu hình build. Chạy song song là do `Core/ParallelSettings.cs`, nên `dotnet test` bình thường cũng đã chạy song song | Bỏ dòng này |
| `git clone ...`, mở solution trong Visual Studio, rồi `dotnet restore`. Không có lệnh `cd` | Gõ tiếp trong cửa sổ vừa dùng để clone thì lỗi `MSB1003`, vì chưa vào thư mục dự án. Chỉ chạy được nếu gõ trong Terminal của VS đang mở solution | Thêm lệnh `cd` |

Chỗ nguy hiểm nhất là lệnh lọc sai. Nó không báo lỗi, màn hình vẫn hiện `succeeded`, nhìn lướt qua sẽ tưởng test đã đậu.

**3. Giọng có phóng đại không?** Không phóng đại nhiều, nhưng nhiều tiêu đề và gạch đầu dòng gắn biểu tượng. Các khối lệnh lồng vào nhau làm vỡ khung Markdown, dán thẳng vào README sẽ hiển thị lộn xộn. Nhóm viết lại, không dán bản này.

Copilot cũng không nhắc tới badge, ảnh minh họa, hay việc CI bỏ qua nhóm `TheInternet`. Nhóm đã bổ sung các phần này.

## AI và test chập chờn

Bộ 20 ca (có phần code do AI hỗ trợ từ Lab 7) xanh 3 lần liên tiếp, tưởng là đã ổn. Đến khi làm theo README trên thư mục trống, ca `CancelOTrangOverview_VeTrangSanPham_GioVanCon` lại rớt vì `StaleElementReferenceException`.

- **Nguyên nhân:** `DienVaTiepTuc` bấm Continue xong không chờ trang Overview. Đếm phần tử trên trang thật thì thấy trang Your Information cũng có `#cancel`, còn nhãn Total chỉ có ở trang Overview. Vì vậy test có thể tìm trúng nút Cancel của trang cũ.
- **Cách sửa:** chờ nhãn Total hiện ra rồi mới làm tiếp. Không dùng `Thread.Sleep` và không dùng `[Retry]`, vì hai cách đó chỉ che lỗi.
- **Kết quả:** trước khi sửa, chạy lặp ca này 4 đợt (tối đa 15 lần mỗi đợt), đợt nào cũng rớt. Sau khi sửa, 60/60 lần đều xanh. Bộ 20 ca và toàn bộ 41 ca đều xanh 3 lần liên tiếp. Chi tiết ở [PR #27](https://github.com/kiennctb01907/Lab_SOF3091--Kiem-thu-nang-cao-cung-AI/pull/27).

Ngoài ra, đoạn ghi log viết ở Lab 6 (có AI hỗ trợ) dùng `Thread.Sleep(50)` để thử ghi lại file. Lúc rà cả dự án ở Lab 8 mới phát hiện, và đã bỏ trong [PR #24](https://github.com/kiennctb01907/Lab_SOF3091--Kiem-thu-nang-cao-cung-AI/pull/24).

## Rút ra

- Lệnh AI đưa ra phải chạy thử, và phải nhìn **số ca đã chạy** chứ không chỉ nhìn chữ `succeeded`.
- Xanh 3 lần chưa chắc là ổn định. Gặp ca rớt ngẫu nhiên thì tìm nguyên nhân, không chạy lại cho tới khi xanh.
