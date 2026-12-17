# Cài đặt và kịch bản demo XML

Phần phụ trách của Nguyễn Hữu Tài (2415141122118).

## Cài đặt

| Thành phần | Cách xử lý |
| --- | --- |
| Tệp nghiệp vụ | `XMLData/QLCAFE.xml` dùng gốc `NewDataSet`. Tệp mẫu có 6 loại món, 4 nhân viên, 10 bàn, 15 món, 3 hóa đơn và 8 dòng hóa đơn. Bảng `TaiKhoan` nằm trong SQL Server. |
| CRUD danh mục | Tab XmlDocument sử dụng DOM để tạo, thay và xóa nút. Tab XDocument sử dụng LINQ to XML. Hai tab làm việc trên cùng tệp và dùng chung quy tắc toàn vẹn. Chọn nguồn XML trên trang của từng danh mục để thêm, sửa, xóa. |
| Kiểm tra và phiên bản | XSD ràng buộc kiểu, độ dài, trạng thái, khóa đơn, khóa ghép và khóa ngoại. Sau XSD, `DataSet.ReadXml` đọc dữ liệu và kiểm tra tổng tiền, số lượng, trạng thái bàn và thanh toán. Lỗi XSD có dòng và cột. SHA-256 đại diện cho nội dung tệp tại thời điểm mở biểu mẫu. |
| Ghi và phục hồi | Mỗi thao tác ghi kiểm tra lại phiên bản dưới khóa, kiểm tra dữ liệu mới, ghi tệp tạm trong cùng thư mục, sao lưu bản hiện tại rồi thay tệp đích. Phục hồi áp dụng cùng quy trình và sao lưu tệp bị thay. |
| Truy vấn và báo cáo | Danh mục hỗ trợ tìm tên, lọc loại, trạng thái, khoảng giá và sắp xếp trước khi phân trang. XPath dùng `XPathNavigator.Evaluate` để đọc cả nút và giá trị tổng hợp. Báo cáo LINQ nối hóa đơn, chi tiết, món, bàn, nhân viên rồi nhóm món và cộng `SoLuong` và `ThanhTien`. |
| XSLT | `XslCompiledTransform` tạo HTML. Tham số `Data` nhận mã món hoặc mã loại cho thực đơn, mã nhân viên cho danh sách nhân viên và mã hóa đơn cho bản in. Trang hóa đơn dùng snapshot SQL hiện tại để in. |
| Đồng bộ | SQL → XML lấy sáu bảng bằng `SqlDataAdapter` rồi ghi `DataSet.WriteXml`. XML → SQL yêu cầu xem trước và xác nhận. Gộp thêm hoặc sửa, Đồng bộ toàn bộ còn xóa bản ghi vắng trong XML. Khi áp dụng, phiên bản XML và SQL phải khớp với bản xem trước. SQL ghi bản sao trước thay đổi, cập nhật và ghi nhật ký trong cùng transaction. |

Báo cáo tính doanh thu từ hóa đơn đã thanh toán và lọc theo ngày thu tiền. Với hóa đơn đã thanh toán cũ thiếu ngày thu tiền, báo cáo dùng ngày lập và quá trình nhập SQL đánh dấu ngày ước tính. Với các trạng thái khác, bộ lọc dùng ngày lập.

## Kịch bản demo

Dùng cơ sở dữ liệu demo riêng, chạy ứng dụng và đăng nhập bằng tài khoản quản trị của cơ sở dữ liệu đó. Giữ bản XML ban đầu để có thể phục hồi sau demo.

1. Mở **Thực đơn đồ uống**, chọn **XML · XmlDocument**, tìm `cà phê`, chọn loại `L001`, đặt giá đến `29000` và sắp xếp giá tăng. Tệp mẫu trả Cà phê đen và Cà phê sữa.
2. Thêm món mã `DEMOXML` giá 28.000 đ. Chuyển sang **XML · XDocument**, tìm mã vừa thêm, sửa giá thành 29.000 đ rồi tải lại trang. Mở món bằng DOM để xác nhận giá mới.
3. Mở **Trung tâm XML**. Kiểm tra XSD trên dữ liệu hiện tại, sau đó đổi một giá thành `-1` trong trình soạn thảo và kiểm tra lại. Dùng dòng lỗi để chỉ vị trí sai. Tải lại bản đã lưu rồi xem cây DOM.
4. Chạy `//Mon[DonGia < 30000]`, `count(//Mon)` và `sum(//HoaDon/TongTien)`. Với tệp mẫu chưa sửa, hai biểu thức tổng hợp lần lượt trả về 15 món và 275.000 đ.
5. Mở HTML thực đơn với `Data=L001`, danh sách nhân viên với `Data=NV001`, hóa đơn với `Data=HD001`. Mở **Báo cáo LINQ** và lọc `HD001`. Tệp mẫu cho doanh thu 75.000 đ và 3 phần đã bán.
6. Chọn **Gộp** rồi **Xem trước thay đổi**. Xác nhận mục thêm `DEMOXML` và kiểm tra món xuất hiện ở nguồn SQL sau khi áp dụng.
7. Xóa `DEMOXML` ở nguồn XML, chọn **Đồng bộ toàn bộ** và xem mục xóa ở bản xem trước. Trên cơ sở dữ liệu demo, áp dụng rồi xuất SQL sang XML để chốt dữ liệu. Mở một bản sao trong Trung tâm XML để minh họa phục hồi tệp.

[Kết quả và lệnh kiểm thử](KetQuaKiemTra.md) · [Đối chiếu nội dung môn học](DoiChieuTaiLieu.md)
