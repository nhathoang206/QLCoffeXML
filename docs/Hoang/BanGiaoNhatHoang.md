# Bàn giao phần Trần Nhật Hoàng

**MSSV:** 2415053122115. **Kho:** `https://github.com/nhathoang206/QLCoffeXML.git`. **Nhánh:** `Nhat-Hoang`.

Bản bàn giao này tuân theo tệp `PHAN_CONG_NHIEM_VU_3_NGUOI_QLCAFEXML (1).md` do người dùng cung cấp. Chỉ tạo và đẩy nhánh cá nhân `Nhat-Hoang`; không đưa lịch sử toàn bộ kho cũ hoặc phần mã của Thắng/Tài vào commit này.

**Phạm vi cập nhật:** Người dùng không yêu cầu ảnh minh chứng hoặc video. Phần kiểm tra JavaScript/responsive đã được bổ sung bằng Chrome và Edge headless. [Kết quả hoàn thiện](HoanThanhNhiemVu_20261217.md).

## Đối chiếu công việc

| Giai đoạn | Phần bàn giao |
|---|---|
| 1 | Razor dùng chung, layout, HomeController, CafeImages, tổng quan/hướng dẫn, CSS/JS, ảnh và thư viện giao diện; tài liệu bộ ảnh và cập nhật giao diện |
| 2 | InvoicesController, InvoiceService, ba view hóa đơn, bốn view danh mục, HoaDon.xslt và tài liệu V3/menu |
| 3 | Hai script điều hướng/smoke, công cụ ServingFlowVerification, README, hướng dẫn chạy và tài liệu kiểm thử |
| 4 | Kịch bản demo, báo cáo hướng dẫn thuyết trình, kiểm tra UI/responsive; ảnh minh chứng và video được loại khỏi phạm vi |

Các tệp dùng chung thuộc phần Hoàng như `_Layout.cshtml` và `cafe-theme.css` được giữ nội dung tích hợp hiện có. Mẫu hóa đơn dùng `XmlXsltService.Transform` và dữ liệu SQL qua giao diện của nhóm.

## Phần cần nhóm tích hợp

Solution/project chính, `Program.cs`, `CafeSchema`, `SqlCafeService`, migration, tài khoản và dịch vụ XML thuộc nền tảng các thành viên khác. Nhánh riêng này không có đủ phụ thuộc để build độc lập; chỉ chạy ứng dụng và các công cụ sau khi tích hợp nền tảng.

`InvoiceService` gọi dịch vụ SQL và audit dùng chung. `Receipt` gọi dịch vụ XSLT dùng chung. Công cụ kiểm thử cũng sử dụng model, migration và dữ liệu mẫu SQL của dự án đầy đủ.

## Bằng chứng trên mã nguồn đầy đủ

Ngày 17/12/2026 đã kiểm tra trên dự án nguồn: 40 luồng phục vụ, 94 điều hướng món, 35 smoke HTTP và 44 MVC fixture đều đạt. Debug/Release build đạt 0 lỗi, 0 cảnh báo. Luồng 65.000đ, nhận 100.000đ, thừa 35.000đ và bản in từ SQL hiện tại đã được kiểm tra.

Database thử được dọn, dữ liệu nghiệp vụ gốc và XML chính giữ nguyên. Các nhóm kiểm tra có phạm vi giao nhau. Những kết quả này không được mô tả thành kết quả chạy mới trên nhánh tách riêng.

## Tài liệu sử dụng

- [Hướng dẫn chạy sau tích hợp](HuongDanChay.md).
- [Hướng dẫn thuyết trình](BaoCaoHuongDanThuyetTrinh_NhatHoang.md).
- [Kịch bản demo](KichBanNghiepVu.md).
- [Đối chiếu tệp bàn giao](RaSoatGit_20261217.md).
- [Danh sách ảnh cần chụp](AnhGiaoDien/README.md).

Đã chạy lại 66 ca UI trên Chrome và 66 trên Edge, kèm 40 luồng, 94 điều hướng, 35 smoke và 44 MVC đều đạt trên bản tích hợp dùng để xác minh. Ảnh/video nằm ngoài phạm vi theo yêu cầu; chưa kiểm chứng máy in vật lý và chưa tích hợp đối soát ngân hàng. Các tài liệu giao diện cũ giữ ngày và kết quả lịch sử để đối chiếu.

## Commit và push tiếp theo

```powershell
git status --short --branch
git add -- QLCafeXML/Controllers/InvoicesController.cs QLCafeXML/Services/InvoiceService.cs
git diff --cached
git commit -m "fix(hoang): update invoice workflow"
git push origin Nhat-Hoang
```

Thay danh sách stage bằng đúng tệp thực tế đã sửa. Nhánh này bàn giao phần Hoàng; việc tích hợp các phần khác thực hiện riêng theo kế hoạch nhóm.
