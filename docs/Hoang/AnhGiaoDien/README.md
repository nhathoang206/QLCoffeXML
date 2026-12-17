# Danh sách ảnh minh họa phần Nhật Hoàng

**Trạng thái cập nhật:** Người dùng đã loại ảnh minh chứng và video khỏi phạm vi nhiệm vụ. Danh sách dưới đây chỉ giữ làm tài liệu tham khảo tùy chọn, không phải công việc còn thiếu. Xem [báo cáo hoàn thiện](../HoanThanhNhiemVu_20261217.md).

Các lệnh khởi chạy bên dưới yêu cầu bản đã tích hợp nền tảng của nhóm; nhánh `Nhat-Hoang` ở kho `QLCoffeXML` chỉ bàn giao phần Hoàng.

Thư mục này hiện chứa danh sách cần chụp, **chưa có ảnh minh chứng mới**. Computer Use không thể điều khiển Cốc Cốc hiện tại vì chưa hỗ trợ kiểm soát URL trên trình duyệt này. Các kiểm tra HTTP/SQL đã đạt không thay thế ảnh chụp trực quan.

Khởi động `tools/ServingFlowVerification -- --serve` theo [hướng dẫn chạy](../HuongDanChay.md), dùng đúng URL và mã hóa đơn trong `artifacts/hoang-serving/latest.json`. Chỉ thao tác trên database thử; khi xong tạo `StopFile` và chờ xác nhận dọn dữ liệu.

| Tên tệp đề xuất | Nội dung cần thấy | Chú thích báo cáo |
|---|---|---|
| `01-tong-quan.webp` | Dashboard, danh sách bàn, thống kê có nguồn dữ liệu thử. | Tổng quan ứng dụng quản lý quán cà phê. |
| `02-thuc-don.webp` | Món có ảnh, bộ lọc và phân trang; kiểm tra cả trang 2. | Thực đơn và điều hướng chi tiết món. |
| `03-ban-phuc-vu.webp` | Có một bàn bận chứa `OpenInvoice`; các bàn còn lại theo dữ liệu thử. | Trạng thái bàn và mở đúng hóa đơn đang phục vụ. |
| `04-hoa-don-65000.webp` | `OpenInvoice`, hai cà phê đen và một cà phê sữa, tổng 65.000đ; nhập 100.000đ để hiện thừa 35.000đ. | Tính tiền thừa trước khi thanh toán. |
| `05-da-thanh-toan.webp` | `PaidInvoice`, tổng 65.000đ, khách đưa 100.000đ, thừa 35.000đ, ngày thu tiền; không còn nút sửa món. | Hóa đơn đã hoàn tất và khóa chỉnh sửa. |
| `06-ban-in.webp` | `/Invoices/Receipt/<PaidInvoice>` lấy đúng mã, món và số tiền. | HTML bản in từ SQL hiện tại qua XML trong bộ nhớ và XSLT. |

Chụp từ trình duyệt thật, không vẽ lại giao diện. Ưu tiên ảnh WebP/PNG rõ nét; ghi lại kích thước cửa sổ và thời điểm chụp trong chú thích. Không để popup, thông tin kết nối hoặc tài liệu cá nhân lọt vào ảnh.

Trước khi ghi “responsive đạt”, thực sự kiểm tra menu, lọc bàn, tìm món, tiền thừa và tràn ngang ở cửa sổ hẹp; ghi rõ kích thước đã thử. Chưa đánh dấu in giấy đạt khi mới xem HTML hoặc Print Preview.
