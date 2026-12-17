# Phần Trần Nhật Hoàng trong dự án QLCafeXML

**Sinh viên:** Trần Nhật Hoàng — **MSSV:** 2415053122115.

Kho bàn giao: `https://github.com/nhathoang206/QLCoffeXML.git`. Nhánh làm việc: **`Nhat-Hoang`**.

Nhánh này chứa riêng các tệp được giao cho Hoàng theo `PHAN_CONG_NHIEM_VU_3_NGUOI_QLCAFEXML (1).md`: giao diện, bàn phục vụ, hóa đơn, thanh toán, mẫu bản in và tài liệu/kiểm thử liên quan. Các tệp được chuyển từ mã dự án hiện có; commit bàn giao không mô tả lại lịch sử tác giả ban đầu của từng tệp.

## Nội dung bàn giao

- Khung Razor, layout, tổng quan, hướng dẫn, CSS, JavaScript, biểu tượng, ảnh món và thư viện giao diện.
- `InvoicesController`, `InvoiceService`, `Views/Invoices` và `Views/Catalog`.
- `XSLT/HoaDon.xslt`: bản in từ snapshot SQL hiện tại → XML trong bộ nhớ → HTML.
- `tools/Check-DrinkNavigation.ps1`, `tools/Smoke-Http.ps1` và `tools/ServingFlowVerification`.
- `tools/UiVerification`: kiểm tra JavaScript và responsive trên Chrome/Edge headless.
- Tài liệu giao diện, hướng dẫn chạy, kịch bản nghiệp vụ và báo cáo hướng dẫn thuyết trình.

## Điều kiện tích hợp và chạy

**Đây là phần mã được phân công, chưa phải ứng dụng chạy độc lập.** Nhánh này chưa có solution/project chính, `Program.cs`, model dùng chung, dịch vụ SQL, tài khoản và dịch vụ XML thuộc phần các thành viên khác. Không thể `dotnet build` hoặc chạy công cụ phục vụ ngay trên riêng nhánh này.

Khi nhóm cung cấp đủ nền tảng và tích hợp các phần với cùng cấu trúc thư mục, thực hiện tại thư mục chứa `QLCafeXML.slnx`:

```powershell
dotnet restore QLCafeXML
dotnet build QLCafeXML -c Release
dotnet run --project QLCafeXML --launch-profile http
```

Cần .NET SDK 10 và SQL Server với cấu hình kết nối riêng. [Hướng dẫn chạy sau tích hợp](docs/Hoang/HuongDanChay.md).

## Kiểm thử bản tích hợp dùng để xác minh

Ngày 17/12/2026 đã chạy lại các kiểm tra trên bản ứng dụng đầy đủ trong thư mục thử, sử dụng đúng các tệp hiện tại của Hoàng cùng nền tảng của nhóm:

| Bộ kiểm tra | Kết quả |
|---|---:|
| Chrome headless ở 5 kích thước màn hình | 66 đạt, 0 lỗi |
| Edge headless ở 5 kích thước màn hình | 66 đạt, 0 lỗi |
| ServingFlowVerification | 40 đạt, 0 lỗi |
| Check-DrinkNavigation | 94 đạt, 0 lỗi |
| Smoke-Http | 35 đạt, 0 lỗi |
| HttpVerification với fixture SQL chỉ đọc | 44 đạt, 0 lỗi |
| Build Debug và Release | 0 lỗi, 0 cảnh báo |

Các con số là kết quả trên bản tích hợp dùng để xác minh, không phải kết quả build độc lập trên nhánh chỉ chứa phần Hoàng. Những nhóm kiểm tra có phạm vi giao nhau. Luồng đã kiểm tra: hóa đơn 65.000đ, nhận 100.000đ, tiền thừa 35.000đ; thanh toán chuyển khoản; đổi bàn và bản in SQL/XSLT. JavaScript dùng BigInt để giữ chính xác tiền thừa đến giới hạn 18 chữ số.

## Tài liệu của Hoàng

- [Bàn giao và phạm vi tệp](docs/Hoang/BanGiaoNhatHoang.md).
- [Kết quả hoàn thiện nhiệm vụ và kiểm tra responsive](docs/Hoang/HoanThanhNhiemVu_20261217.md).
- [Biên bản đối chiếu Git](docs/Hoang/RaSoatGit_20261217.md).
- [Hướng dẫn thuyết trình và câu hỏi bảo vệ](docs/Hoang/BaoCaoHuongDanThuyetTrinh_NhatHoang.md).
- [Kịch bản demo nghiệp vụ](docs/Hoang/KichBanNghiepVu.md).
- [Hướng dẫn chạy kiểm tra giao diện](tools/UiVerification/README.md).

Theo yêu cầu cập nhật, ảnh minh chứng và video nằm ngoài phạm vi. Phần mã, kiểm thử và tài liệu của Hoàng đã hoàn thiện theo phạm vi này. CSS in đã được kiểm tra trên trình duyệt; chưa xác nhận máy in vật lý. Chuyển khoản chưa có đối soát ngân hàng tự động.

## Cập nhật đúng nhánh

```powershell
git clone --branch Nhat-Hoang https://github.com/nhathoang206/QLCoffeXML.git
cd QLCoffeXML
git status --short --branch
```

Chọn đúng các tệp của Hoàng khi stage, sau đó commit và `git push origin Nhat-Hoang`. Không đưa cấu hình SQL riêng, mật khẩu, khóa, `bin/`, `obj/` hoặc database/backup vào commit.
