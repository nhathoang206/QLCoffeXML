# Kịch bản bàn phục vụ, hóa đơn và thanh toán — Nhật Hoàng

Điều kiện: áp dụng cho bản dự án đã tích hợp đủ nền tảng của nhóm. Nhánh riêng tại kho `QLCoffeXML` chỉ chứa phần Hoàng; kết quả kiểm thử nêu dưới đây được ghi nhận trên dự án nguồn đầy đủ.

Thao tác trên database demo riêng. Có thể chuẩn bị ứng dụng và dữ liệu thử bằng `dotnet run --project tools/ServingFlowVerification -- --serve`; mở URL trong `artifacts/hoang-serving/latest.json`. Hai mã `PaidInvoice` và `OpenInvoice` thay đổi theo lần chạy, không mặc định chúng luôn là HD004/HD006.

## 1. Chứng minh nghiệp vụ

| Bước | Thao tác | Kết quả cần quan sát |
|---|---|---|
| 1 | Mở Bàn phục vụ; thử lọc trạng thái/tìm mã bàn. | Bộ đếm và danh sách phù hợp. Kiểm tra bộ lọc bằng trình duyệt, vì HTTP smoke không chạy JS. |
| 2 | Mở bàn trống, chọn nhân viên. | Sang hóa đơn mới; bàn chuyển Có khách. |
| 3 | Gọi hai Cà phê đen M001 (20.000đ/phần) và một Cà phê sữa M002 (25.000đ/phần). | Hai dòng, tổng 65.000đ. Dùng dữ liệu mẫu đúng giá hoặc kiểm tra lại giá trước khi quay. |
| 4 | Sửa Cà phê đen thành 3 rồi về 2; bỏ/thêm lại Cà phê sữa. | Tổng lần lượt 85.000đ, 65.000đ, 40.000đ rồi 65.000đ. |
| 5 | Đổi sang bàn trống khác và nhân viên khác. | Bàn cũ Trống; bàn mới Có khách; hóa đơn giữ các món đã gọi. |
| 6 | Nhập tiền khách 64.000đ. | JS hiển thị thiếu 1.000đ; server từ chối thanh toán, hóa đơn vẫn mở và bàn vẫn Có khách. |
| 7 | Nhập 100.000đ, chọn Tiền mặt, xác nhận thanh toán. | Tổng 65.000đ, khách đưa 100.000đ, tiền thừa 35.000đ; có ngày thu tiền thật; bàn Trống. |
| 8 | Mở lại hóa đơn đã thanh toán. | Không còn biểu mẫu sửa món/thanh toán; server cũng từ chối sửa nếu gửi lại yêu cầu. |
| 9 | Bấm In hóa đơn 80 mm. | Tab HTML do XSLT thật tạo có mã hóa đơn, món, tổng, tiền khách và tiền thừa; hóa đơn mới không cần xuất XML trước. |
| 10 | Lập hóa đơn thử khác, thanh toán Chuyển khoản. | Ghi phương thức Chuyển khoản, không ghi tiền mặt nhận. Nhân viên tự xác nhận đã nhận tiền; ứng dụng chưa tích hợp ngân hàng. |
| 11 | Lập hóa đơn thử khác rồi hủy; Admin xóa hóa đơn đã hủy. | Bàn được giải phóng; chỉ hóa đơn đã hủy mới được xóa. |

Luồng ở bước 2–11 đã được công cụ kiểm chứng qua HTTP và SQL thật trên database tạm. Bộ lọc JS, tiền thừa, hủy hộp thoại xác nhận và responsive đã được kiểm tra bằng Chrome/Edge headless. CSS in được đo chiều rộng 74 mm; chưa kiểm chứng máy in vật lý. Ảnh minh chứng và video không thuộc phạm vi bàn giao theo yêu cầu cập nhật.

## 2. Lời thuyết trình khoảng 40 giây

“Em là Trần Nhật Hoàng, phụ trách bàn phục vụ, hóa đơn, thanh toán và giao diện. Khi mở bàn, hệ thống lập hóa đơn đang phục vụ. Em gọi hai cà phê đen và một cà phê sữa, tổng 65.000 đồng. Giá được chốt lúc gọi; sửa số lượng hay bỏ món sẽ tính lại tổng tại server. Khách đưa 100.000 đồng thì tiền thừa là 35.000 đồng. Thanh toán ghi thời gian thu tiền, khóa sửa và trả bàn về trạng thái trống. Bản in dùng dữ liệu SQL mới nhất, tạo XML trong bộ nhớ rồi chuyển bằng XSLT; không phải xuất XML trước.”

Tập bấm giờ theo tốc độ nói thực tế, không khẳng định đoạn video đã có đúng thời lượng.

## 3. Cảnh quay đề xuất cho đoạn 00:47,5–01:28

| Khoảng thời gian tương đối | Cảnh |
|---|---|
| 0–5 giây | Bàn phục vụ và mở một bàn trống. |
| 5–15 giây | Chọn món nhanh, hiện hai dòng tổng 65.000đ. |
| 15–22 giây | Sửa/bỏ món hoặc chuyển bàn; giữ thao tác ngắn, thấy kết quả. |
| 22–32 giây | Tiền khách 100.000đ, tiền thừa 35.000đ, xác nhận thanh toán. |
| 32–40,5 giây | Trạng thái đã thanh toán, bàn được giải phóng và bản in. |

Trước khi bàn giao video thật: kiểm tra chữ/số đọc được, không lộ chuỗi kết nối, đúng trạng thái và giá, không dùng ảnh dựng để mô tả thao tác thật; phát lại toàn bộ phần Hoàng. Nếu bản ghi đầy đủ cần dài hơn, thống nhất mốc với nhóm trước khi cắt.

## 4. Vị trí mã để trả lời bảo vệ

- `Controllers/InvoicesController.cs`: nhận biểu mẫu có CSRF; Create/Line/Header/Finish/Receipt.
- `Services/InvoiceService.cs`: transaction; kiểm tra đang mở; giữ đơn giá; tính tổng; chuyển bàn; ngày thu tiền và kiểm tra tiền nhận.
- `Views/Invoices/Detail.cshtml`: món, tiền khách, tiền thừa và biểu mẫu theo trạng thái.
- `wwwroot/js/site.js`: ảnh xem trước, tìm bàn/món và hiển thị tiền thừa. Server vẫn kiểm tra lại.
- `XSLT/HoaDon.xslt`: bản in từ snapshot SQL, tham số mã hóa đơn và CSS khi in.

Chưa thử máy in vật lý và chưa tích hợp ngân hàng; nêu đúng giới hạn khi trả lời.
