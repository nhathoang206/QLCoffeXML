# Hoàn thiện nhiệm vụ Nhật Hoàng ngày 17 tháng 12 năm 2026

**Sinh viên:** Trần Nhật Hoàng — 2415053122115. **Kho:** `QLCoffeXML`. **Nhánh:** `Nhat-Hoang`.

Theo yêu cầu cập nhật của người dùng, ảnh minh chứng và video được loại khỏi phạm vi bàn giao. Lượt này hoàn thiện kiểm tra JavaScript/responsive, sửa lỗi phát hiện trên trình duyệt và cập nhật hướng dẫn sử dụng. Không coi ảnh/video là nhiệm vụ còn thiếu.

## Phần đã hoàn thành

| Phần được giao | Kết quả |
|---|---|
| Giao diện và tài nguyên | Đủ layout, tổng quan, danh mục, bàn/hóa đơn, CSS/JS, ảnh món, biểu tượng và thư viện |
| Bàn và hóa đơn | Tạo hóa đơn, gọi/sửa/bỏ món, chuyển bàn/nhân viên, đồng bộ trạng thái, hủy và giới hạn xóa đã có kiểm thử SQL/HTTP |
| Thanh toán | Đã kiểm tra tiền mặt, chuyển khoản, tổng 65.000đ, nhận 100.000đ và thừa 35.000đ; sửa tính toán số tiền lớn tại trình duyệt |
| Bản in | Đúng dữ liệu SQL hiện tại qua XML/XSLT; chiều rộng nội dung CSS in 74 mm được đo trên Chrome và Edge |
| JavaScript và responsive | 66 ca đạt trên mỗi trình duyệt Chrome và Edge, 5 kích thước màn hình |
| Hướng dẫn và thuyết trình | Đã có hướng dẫn chạy, kịch bản demo, lời nói mẫu và câu hỏi bảo vệ; bổ sung hướng dẫn chạy kiểm tra UI |
| Ảnh minh chứng và video | Ngoài phạm vi theo yêu cầu mới |

## Hai lỗi đã sửa

**Mất chính xác tiền thừa:** JavaScript `Number` làm tròn số nguyên lớn. Với tiền khách `999999999999999999` và tổng 65.000đ, bản cũ hiện `999.999.999.999.935.000đ` thay vì `999.999.999.999.934.999đ`. `updateChange` hiện dùng `BigInt` cho phép trừ và định dạng số nguyên VND chính xác.

**Tiền vượt giới hạn:** trình duyệt trước đây vẫn xem chuỗi 19 chữ số là đầu vào hợp lệ. Bản mới yêu cầu 1–18 chữ số, báo lỗi rõ ràng cho tiền trống/âm/lẻ/quá dài, gọi `setCustomValidity` và cập nhật `aria-invalid`. Chuyển khoản xóa lỗi tiền mặt và tắt ô tiền khách. Kiểm tra server hiện có vẫn giữ vai trò quyết định khi lưu thanh toán.

## Kết quả xác minh mới

| Kiểm tra | Kết quả |
|---|---:|
| Chrome 159.0.8154.59 | 66 đạt, 0 lỗi |
| Edge 159.0.4402.55 | 66 đạt, 0 lỗi |
| ServingFlowVerification | 40 đạt, 0 lỗi |
| Check-DrinkNavigation | 94 đạt, 0 lỗi |
| Smoke-Http | 35 đạt, 0 lỗi |
| HttpVerification dùng fixture SQL chỉ đọc | 44 đạt, 0 lỗi |
| Build Release ứng dụng tích hợp | 0 lỗi, 0 cảnh báo |
| Cú pháp site.js và verify.mjs | Đạt |

Các nhóm có phạm vi giao nhau, không cộng thành số chức năng độc lập.

Kích thước đã kiểm tra: **320×812, 390×844, 768×1024, 1024×768 và 1440×900**. Bảy trang gồm Tổng quan, Thực đơn, Chi tiết món, Bàn phục vụ, Hóa đơn mở, Hóa đơn đã thanh toán và Hướng dẫn đều không tràn chiều rộng tài liệu trong các cấu hình này. Bảng chi tiết vẫn có thể cuộn bên trong vùng table-responsive.

Menu và focus bàn phím, tìm bàn/món không dấu, trạng thái rỗng, ảnh dự phòng, tiền thừa/thiếu, chuyển phương thức, hủy xác nhận và CSS in được kiểm tra bằng JavaScript chạy trong trình duyệt thật ở chế độ headless. Không ghi ảnh, video hoặc trace.

## Môi trường kiểm thử và dữ liệu

Nhánh riêng của Hoàng chưa chứa nền tảng của các thành viên khác. Để xác minh, dùng bản tích hợp trong thư mục artifacts: nền tảng lấy từ mã dự án nguồn, các tệp của Hoàng được chép từ đúng nhánh hiện tại, gồm bản sửa site.js. Không đưa nền tảng hoặc cấu hình SQL riêng vào commit của Hoàng.

Lượt SQL/HTTP cuối: `87df4e3f2e4643a3a77d164b0be16c96`. Database thử đã được dọn qua StopFile; kết quả cuối `40 passed, 0 failed`. Dữ liệu nghiệp vụ gốc và byte XML chính giữ nguyên. Trình duyệt chỉ làm việc trên phiên localhost/database thử này; hủy hộp thoại thanh toán được xác nhận không gửi POST nghiệp vụ.

Kết quả UI JSON cục bộ trong `tools/UiVerification/results/chrome-final.json` và `msedge-final.json`; thư mục này được bỏ qua trong Git. Xem [hướng dẫn kiểm tra UI](../../tools/UiVerification/README.md) để chạy lại trên một bản đã tích hợp.

Phần mã, kiểm thử và tài liệu thuộc trách nhiệm Hoàng đã hoàn thiện trong phạm vi cập nhật. Việc ghép nền tảng các thành viên khác để chạy độc lập từ kho mới thuộc bước tích hợp nhóm. Kiểm thử CSS in không xác nhận máy in vật lý; ứng dụng chưa tích hợp đối soát chuyển khoản tự động.
