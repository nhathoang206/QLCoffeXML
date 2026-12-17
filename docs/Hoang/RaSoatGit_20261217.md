# Đối chiếu tệp phần Nhật Hoàng ngày 17 tháng 12 năm 2026

**Thành viên:** Trần Nhật Hoàng — 2415053122115. **Kho đích:** `QLCoffeXML`. **Nhánh đích:** `Nhat-Hoang`.

Nguồn đối chiếu là tệp `PHAN_CONG_NHIEM_VU_3_NGUOI_QLCAFEXML (1).md`. Kho đích được xác nhận chưa có nhánh trước khi bàn giao. Tạo một lịch sử commit mới chỉ chứa phần được giao cho Hoàng, không chuyển toàn bộ lịch sử dự án nguồn.

## Danh sách nhóm tệp

| Nhóm | Số tệp |
|---|---:|
| Tệp cụ thể trong phân công, tính một lần cho các tệp cập nhật lặp, có README | 35 |
| Ảnh menu gồm 15 PNG, 15 WebP và placeholder SVG | 31 |
| Thư viện giao diện và giấy phép dưới wwwroot/lib | 60 |
| Công cụ ServingFlowVerification gồm Program.cs và csproj | 2 |
| Tài liệu bổ sung dưới docs/Hoang | 6 |
| Tổng lần bàn giao ban đầu | 134 |

Các thư viện được giữ giấy phép đi kèm. Ảnh lớn nhất khoảng 2,4 MB; không có tệp vượt giới hạn 100 MB của GitHub. Các tệp mã, ảnh và thư viện được sao chép theo danh sách cho phép và đối chiếu SHA-256 với bản nguồn; README và tài liệu bàn giao được điều chỉnh cho kho đích.

## Nội dung chủ động không đưa vào

Không sao chép `Program.cs`, solution/project chính, tài khoản, controller danh mục, dịch vụ SQL, migration, model dùng chung, dữ liệu/schema XML hoặc dịch vụ XML thuộc phần thành viên khác. Không đưa cấu hình SQL riêng, khóa, build output, backup, artifacts hoặc tài liệu tham khảo PDF/DOCX vào commit.

Vì chưa có nền tảng của nhóm trong kho mới, không kết luận nhánh này có thể build độc lập. Xem [README](../../README.md) và [bàn giao](BanGiaoNhatHoang.md) để biết điều kiện tích hợp.

## Kết quả đã xác minh ở dự án nguồn

Mã hóa đơn lấy từ trạng thái nguồn `7124113`: đã sửa lỗi lọc ngày đến `31/12/9999`, yêu cầu tiền khách khi thanh toán tiền mặt và bổ sung kiểm thử rollback/đầu vào sai.

Trên dự án đầy đủ ngày 17/12/2026: build Debug/Release đạt; 40 luồng phục vụ, 94 điều hướng, 35 smoke và 44 MVC đạt. Đây là kết quả trước khi tách phần Hoàng, có phạm vi giao nhau, không phải một lần build mới của kho đích.

Tài liệu thuyết trình được bổ sung trong `docs/Hoang/BaoCaoHuongDanThuyetTrinh_NhatHoang.md`.

## Lượt hoàn thiện theo yêu cầu mới

Ảnh minh chứng và video được loại khỏi phạm vi. Bổ sung 5 tệp công cụ `tools/UiVerification` và 1 báo cáo hoàn thiện, nâng tổng số tệp bàn giao lên 140. `node_modules` và kết quả runtime được Git bỏ qua.

Đã sửa mất chính xác tiền thừa số lớn và chặn tiền sai định dạng/quá giới hạn tại giao diện. Chạy 66 ca trên mỗi Chrome/Edge ở 5 kích thước màn hình; chạy lại 40 luồng, 94 điều hướng, 35 smoke, 44 MVC và build Release đều đạt trên bản tích hợp thử. Nền tảng của nhóm vẫn nằm ngoài commit của Hoàng. Xem [báo cáo hoàn thiện](HoanThanhNhiemVu_20261217.md).
