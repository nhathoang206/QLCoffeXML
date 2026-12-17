# Kiểm tra giao diện phần Nhật Hoàng

Công cụ chạy JavaScript và bố cục thật bằng Chrome hoặc Edge headless. Có 66 ca cho mỗi trình duyệt, bao gồm các màn hình rộng 320, 390, 768, 1024 và 1440 px. Không chụp ảnh, quay video hoặc ghi trace.

## Điều kiện

- Node.js 20 trở lên và Chrome hoặc Edge đã cài.
- Bản ứng dụng đã tích hợp nền tảng SQL, model và dịch vụ XML của nhóm; riêng nhánh Hoàng chưa đủ để chạy ASP.NET.
- SQL Server có quyền tạo/dọn database thử cho `ServingFlowVerification`.

## Khởi động dữ liệu thử

Tại gốc bản đã tích hợp, mở terminal thứ nhất:

```powershell
dotnet run --project tools/ServingFlowVerification -- --serve
```

Chờ `READY FOR UI REVIEW`. Metadata `artifacts/hoang-serving/latest.json` chứa URL localhost, database thử và hai mã hóa đơn. Không tự đổi metadata để trỏ vào database vận hành.

## Chạy kiểm tra

Mở terminal thứ hai tại gốc dự án:

```powershell
cd tools/UiVerification
npm.cmd ci --ignore-scripts
npm.cmd test -- --review ../../artifacts/hoang-serving/latest.json --browser chrome --output results/chrome.json
npm.cmd test -- --review ../../artifacts/hoang-serving/latest.json --browser msedge --output results/edge.json
```

Có thể truyền đường dẫn tuyệt đối tới metadata nếu công cụ nằm trong nhánh Hoàng còn ứng dụng thử nằm trong một thư mục tích hợp khác. Hai lệnh dùng trình duyệt cài sẵn với profile tạm riêng; không dùng phiên đăng nhập cá nhân.

Công cụ chỉ chấp nhận URL localhost và database có tên do ServingFlowVerification sinh. Các trang bên ngoài origin localhost bị chặn. Nó đăng nhập tài khoản demo, đọc trang, thử các tương tác tại trình duyệt và hủy hộp thoại thanh toán; không tạo/thanh toán/xóa dữ liệu nghiệp vụ.

## Phạm vi

- Tràn ngang của tài liệu ở 7 trang × 5 kích thước màn hình.
- Menu điện thoại, trạng thái inert, vòng Tab, Escape và trả lại focus.
- Lọc bàn bận/đặt trước, tìm không dấu, trạng thái rỗng và đặt lại.
- Tìm món nhanh, ảnh xem trước và ảnh dự phòng khi tải lỗi.
- Tiền thừa 35.000đ, tiền thiếu 1.000đ, tiền trống/âm/lẻ/quá giới hạn, số nguyên 18 chữ số.
- Chuyển khoản bật/tắt yêu cầu nhập tiền mặt; hủy hộp thoại không gửi POST thanh toán.
- Menu tài khoản, khóa chỉnh sửa hóa đơn đã thanh toán, CSS in 74 mm và lỗi JavaScript chưa xử lý.

Kết quả JSON nằm trong `results/`, được Git bỏ qua cùng `node_modules/`. Exit code bằng 1 nếu có ca lỗi. Đây là kiểm tra chức năng và kích thước bố cục tự động, không xác nhận thẩm mỹ mọi chi tiết, máy in vật lý hoặc đối soát ngân hàng.

## Dọn dữ liệu thử

Tại gốc bản tích hợp:

```powershell
$review = Get-Content -Raw artifacts/hoang-serving/latest.json | ConvertFrom-Json
New-Item -ItemType File -Path $review.StopFile -Force
```

Chờ terminal thứ nhất xác nhận dọn database và dữ liệu nghiệp vụ gốc giữ nguyên. Máy chủ thử tự kết thúc sau tối đa 30 phút.
