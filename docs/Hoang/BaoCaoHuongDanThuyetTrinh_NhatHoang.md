# Báo cáo và hướng dẫn thuyết trình nhiệm vụ Trần Nhật Hoàng

**Đề tài:** Website quản lý quán cà phê QLCafeXML

**Sinh viên:** Trần Nhật Hoàng

**MSSV:** 2415053122115

**Phần phụ trách:** Bàn phục vụ, hóa đơn, thanh toán và giao diện

**Ngày biên soạn:** 17/12/2026

Tài liệu giúp Hoàng trình bày phần được phân công, thao tác demo và trả lời câu hỏi bảo vệ. Trọng tâm là chứng minh một luồng phục vụ hoàn chỉnh: mở bàn, gọi món, tính tổng, nhận tiền, giải phóng bàn và tạo bản in bằng XML/XSLT.

**Áp dụng cho bản đã tích hợp:** Nhánh `Nhat-Hoang` tại `QLCoffeXML` chỉ bàn giao phần Hoàng; cần nền tảng của nhóm để chạy demo. Các kết quả kiểm thử và commit lịch sử trong tài liệu được ghi nhận trên dự án nguồn trước khi tách, không phải các kết quả chạy mới của kho đích.

**Cập nhật hoàn thiện:** Đã chạy lại bản tích hợp thử với mã hiện tại: 66 ca UI đạt trên Chrome và 66 trên Edge, kèm 40 luồng, 94 điều hướng, 35 smoke và 44 MVC đều đạt. Ảnh minh chứng và video được loại khỏi phạm vi theo yêu cầu của người dùng. Chi tiết tại [báo cáo hoàn thiện](HoanThanhNhiemVu_20261217.md).

**Cách sử dụng:** Đọc mục 1 để nắm phạm vi, tập lời nói ở mục 2 cùng thao tác ở mục 3, sau đó ôn mã nguồn và câu hỏi ở mục 4–6. Thời lượng gợi ý cho phần đầy đủ là khoảng 7 phút, cần bấm giờ khi tập. Nếu chỉ có khoảng 40 giây, dùng mục 7.

## 1 Phạm vi nhiệm vụ của Hoàng

### 1.1 Công việc theo phân công

| Nhóm công việc | Nội dung cần trình bày |
|---|---|
| Giao diện dùng chung | Bố cục, thanh điều hướng, màu sắc, trang tổng quan, ảnh món, trang hướng dẫn và giao diện danh mục |
| Bàn phục vụ | Xem trạng thái bàn, mở bàn trống, vào đúng hóa đơn của bàn đang phục vụ |
| Hóa đơn | Tạo hóa đơn; thêm, sửa, bỏ món; đổi bàn và nhân viên; cập nhật tổng tiền |
| Thanh toán | Tiền mặt, chuyển khoản, kiểm tra tiền khách, tính tiền thừa, ghi thời điểm thu tiền |
| Kết thúc phục vụ | Thanh toán hoặc hủy giải phóng bàn; khóa sửa hóa đơn đã kết thúc; Admin chỉ xóa hóa đơn đã hủy |
| Bản in | Lấy snapshot SQL hiện tại, chuyển thành XML trong bộ nhớ, gọi XSLT để tạo HTML có CSS phục vụ in giấy 80 mm |
| Kiểm thử và tài liệu | Kiểm tra luồng 65.000đ, điều hướng món, render trang HTTP; hướng dẫn chạy và kịch bản demo |

### 1.2 Ranh giới với hai thành viên còn lại

Thắng phụ trách nền tảng SQL, tài khoản, phân quyền, danh mục phía controller/service và tích hợp. Tài phụ trách dịch vụ XML, DOM, XDocument, XSD, XPath, LINQ và dịch vụ chuyển đổi XSLT. Hoàng gọi các dịch vụ dùng chung và phụ trách mẫu bản in `HoaDon.xslt`.

Khi nói về giao diện danh mục, có thể nói: “Em phụ trách phần hiển thị trong `Views/Catalog`; phần controller và dịch vụ dữ liệu được tích hợp với các thành viên trong nhóm.” Khi nói về bản in, phân biệt mẫu XSLT hóa đơn của Hoàng với dịch vụ chạy XSLT dùng chung.

Phân công là phạm vi phụ trách và giải thích khi bảo vệ; không dùng số dòng mã trên Git để khẳng định mọi tệp đều do một người viết mới. Trong kho nguồn `QLCapheXML`, các cập nhật của Hoàng và Thắng đã được hợp nhất tại commit `ceaac59`; kho đích `QLCoffeXML` được bàn giao riêng nhánh Hoàng theo yêu cầu mới.

## 2 Lời thuyết trình mẫu khoảng bảy phút

### 2.1 Giới thiệu và nhiệm vụ từ 0 phút đến 40 giây

**Màn hình:** Trang Tổng quan.

> Em chào thầy cô. Em là Trần Nhật Hoàng, MSSV 2415053122115. Trong đề tài website quản lý quán cà phê, em phụ trách bàn phục vụ, hóa đơn, thanh toán và giao diện. Phần của em hỗ trợ nhân viên từ lúc khách vào bàn đến lúc gọi món, thanh toán và in hóa đơn. Sau đây em sẽ trình bày bằng một tình huống có tổng tiền 65.000 đồng.

### 2.2 Cách tổ chức phần xử lý từ 40 giây đến 1 phút 30 giây

**Màn hình:** Bàn phục vụ; chưa cần mở code.

> Giao diện được xây dựng bằng Razor View, CSS và JavaScript. Khi nhân viên gửi biểu mẫu, `InvoicesController` nhận yêu cầu rồi gọi `InvoiceService` để kiểm tra và xử lý nghiệp vụ. Dữ liệu hóa đơn được lưu trong SQL Server thông qua phần dịch vụ dùng chung. Các thao tác liên quan đến cả bàn và hóa đơn được thực hiện trong transaction, để khi có lỗi thì không lưu dở dang một phần.
>
> Màn hình bàn phục vụ cho biết bàn trống và bàn đang có khách. Chọn bàn đang phục vụ sẽ mở hóa đơn hiện có. Khi tạo hóa đơn mới, hệ thống kiểm tra để một bàn không có hai hóa đơn đang mở.

### 2.3 Demo gọi món và chuyển bàn từ 1 phút 30 giây đến 3 phút

**Thao tác:** Mở một bàn trống, chọn nhân viên, gọi 2 cà phê đen và 1 cà phê sữa.

> Em chọn một bàn trống và tạo hóa đơn. Lúc này bàn chuyển sang Có khách. Em thêm hai cà phê đen, mỗi phần 20.000 đồng, và một cà phê sữa 25.000 đồng. Tổng tiền là 2 nhân 20.000 cộng 25.000, bằng 65.000 đồng.
>
> Nhân viên có thể sửa số lượng hoặc bỏ món, và server tính lại tổng theo chi tiết hóa đơn. Đơn giá được giữ tại thời điểm gọi món, nên thay đổi giá trong thực đơn sau đó không làm đổi giá dòng món đã ghi nhận. Nếu chuyển bàn, hệ thống cập nhật bàn cũ về Trống, bàn mới sang Có khách và giữ nguyên các món đã gọi.

Nếu thời gian ngắn, chỉ sửa số lượng từ 2 lên 3 rồi về 2. Nếu còn thời gian, demo thêm bỏ món và đổi bàn theo mục 3.

### 2.4 Demo thanh toán từ 3 phút đến 4 phút 30 giây

**Thao tác:** Nhập 64.000đ và thử thanh toán; sau đó nhập 100.000đ để thanh toán thành công.

> Với tổng 65.000 đồng, nếu khách đưa 64.000 đồng thì còn thiếu 1.000 đồng. Giao diện hiển thị số tiền thiếu và phía server cũng từ chối thanh toán. Hóa đơn vẫn ở trạng thái Chưa thanh toán, bàn vẫn đang có khách.
>
> Khi khách đưa 100.000 đồng, tiền thừa là 35.000 đồng. Em xác nhận thanh toán. Hệ thống ghi phương thức, tiền khách đưa và ngày thu tiền theo múi giờ Việt Nam; đồng thời chuyển hóa đơn sang Đã thanh toán và trả bàn về Trống. Hóa đơn đã thanh toán không được sửa món hoặc xóa để bảo toàn dữ liệu doanh thu.
>
> Hệ thống cũng có lựa chọn Chuyển khoản. Với lựa chọn này, nhân viên xác nhận đã nhận tiền trước khi hoàn tất; ứng dụng hiện chưa tự đối soát với ngân hàng.

### 2.5 Giải thích XML và bản in từ 4 phút 30 giây đến 5 phút 40 giây

**Thao tác:** Bấm In hóa đơn 80 mm, chỉ vào mã hóa đơn, các món và tiền thừa.

> Đây là phần kết nối nghiệp vụ của em với công nghệ XML. Khi in, controller lấy snapshot dữ liệu SQL hiện tại rồi dùng `GetXml()` tạo XML trong bộ nhớ. XML đó được đưa vào dịch vụ chuyển đổi cùng mẫu `HoaDon.xslt` và mã hóa đơn cần in.
>
> Trong XSLT, mã hóa đơn được dùng để chọn đúng hóa đơn và các dòng món liên quan. Kết quả trả về là HTML hiển thị tên món, số lượng, đơn giá, tổng tiền, tiền khách và tiền thừa. Nhờ lấy SQL hiện tại, hóa đơn vừa tạo có thể in ngay mà không cần xuất ra tệp XML trước. CSS có chế độ in với nội dung rộng 74 mm, dành cho khổ giấy 80 mm khi chọn đúng cấu hình máy in.

### 2.6 Kiểm thử và kết thúc từ 5 phút 40 giây đến 7 phút

**Màn hình:** Bảng kết quả kiểm thử trong tài liệu hoặc log đã chuẩn bị.

> Để kiểm tra, em dùng database thử riêng và ứng dụng MVC thật. Bộ luồng phục vụ có 40 kiểm tra đạt; bộ điều hướng có 94 kiểm tra đạt cho 15 món ở các nguồn SQL, DOM và XDocument; bộ smoke HTTP có 35 kiểm tra đạt. Bộ MVC fixture cũng đạt 44 kiểm tra. Các nhóm này có phạm vi giao nhau nên em trình bày riêng từng nhóm.
>
> Các tình huống được kiểm tra gồm thiếu tiền, tiền sai định dạng, số lượng không hợp lệ, thanh toán lặp, khóa sửa sau thanh toán và rollback khi chuyển bàn với nhân viên không tồn tại. Dữ liệu nghiệp vụ gốc được đối chiếu không đổi sau lượt thử.
>
> Phần của em đã nối được luồng bàn, hóa đơn, thanh toán và bản in. Hướng phát triển tiếp theo là đối soát chuyển khoản tự động và kiểm chứng thêm trên máy in thực tế. Em xin kết thúc phần trình bày và sẵn sàng trả lời câu hỏi của thầy cô.

## 3 Hướng dẫn thao tác demo

### 3.1 Chuẩn bị trước buổi bảo vệ

Mở solution `QLCafeXML.slnx`. Dùng database demo riêng để tập các thao tác tạo, hủy và thanh toán. Cách chuẩn bị sẵn dữ liệu thử trong dự án:

```powershell
dotnet run --project tools/ServingFlowVerification -- --serve
```

Công cụ cần SQL Server đang chạy và quyền tạo/xóa database thử. Chờ dòng `READY FOR UI REVIEW`, rồi mở đúng URL được in ra. Chế độ này đã chạy các kiểm tra và giữ lại dữ liệu để xem giao diện. Đăng nhập tài khoản của database mẫu: `admin` / `12345`.

Thông tin phiên demo nằm ở `artifacts/hoang-serving/latest.json`:

- `Url`: địa chỉ ứng dụng của phiên hiện tại.
- `OpenInvoice`: hóa đơn đang mở, đã có các món tổng 65.000đ.
- `PaidInvoice`: hóa đơn đã thanh toán 65.000đ, nhận 100.000đ và thừa 35.000đ.
- `StopFile`: đường dẫn tệp dùng để kết thúc phiên và dọn database thử.

**Không học thuộc mã hóa đơn hoặc cổng URL:** chúng có thể thay đổi mỗi lần chạy. Muốn demo đầy đủ từ đầu, mở một bàn khác đang Trống. Nếu cần demo ngắn hoặc khôi phục mạch trình bày, mở hóa đơn `OpenInvoice` có sẵn.

Chuẩn bị trước các tab Tổng quan, Bàn phục vụ và tài liệu này. Mở sẵn `InvoicesController.cs`, `InvoiceService.cs`, `HoaDon.xslt` trong IDE. Kiểm tra giá M001 là 20.000đ và M002 là 25.000đ trên dữ liệu mẫu trước khi trình bày phép tính 65.000đ.

### 3.2 Thứ tự bấm và kết quả cần quan sát

| Bước | Thao tác | Kết quả để chỉ cho giảng viên |
|---|---|---|
| 1 | Vào Bàn phục vụ, chọn một bàn Trống, chọn nhân viên rồi tạo hóa đơn | Có mã hóa đơn; bàn chuyển Có khách |
| 2 | Chọn Cà phê đen M001, số lượng 2, thêm vào hóa đơn | Thành tiền 40.000đ |
| 3 | Thêm Cà phê sữa M002, số lượng 1 | Tổng 65.000đ |
| 4 | Sửa M001 thành 3 rồi lưu; sau đó sửa về 2 | Tổng lần lượt 85.000đ rồi 65.000đ |
| 5 | Nếu còn thời gian, bỏ M002 rồi thêm lại 1 phần | Tổng 40.000đ rồi trở lại 65.000đ |
| 6 | Nếu còn thời gian, đổi sang bàn khác đang Trống và nhân viên khác | Món không đổi; bàn cũ Trống, bàn mới Có khách |
| 7 | Chọn Tiền mặt, nhập 64.000đ, gửi thanh toán và xác nhận | Báo thiếu tiền; hóa đơn và bàn giữ trạng thái đang phục vụ |
| 8 | Nhập 100.000đ, chỉ vào tiền thừa 35.000đ, bấm thanh toán và xác nhận | Hóa đơn Đã thanh toán; hiện ngày thu, phương thức, tiền khách và tiền thừa |
| 9 | Chỉ vào phần chi tiết hóa đơn đã thanh toán | Không còn biểu mẫu sửa món hoặc thanh toán |
| 10 | Bấm In hóa đơn 80 mm | Tab bản in có đúng mã, hai dòng món, tổng 65.000đ, nhận 100.000đ, thừa 35.000đ |
| 11 | Quay về Bàn phục vụ | Bàn vừa thanh toán đã Trống |

Nếu được hỏi về chuyển khoản hoặc hủy hóa đơn, dùng một hóa đơn demo mới. Chọn Chuyển khoản để chứng minh không cần tiền mặt nhận; chọn Hủy để chứng minh giải phóng bàn. Chỉ hóa đơn đã hủy mới có thao tác xóa dành cho Admin.

### 3.3 Kết thúc phiên demo thử

Trong PowerShell khác, tại thư mục dự án:

```powershell
$review = Get-Content -Raw artifacts/hoang-serving/latest.json | ConvertFrom-Json
New-Item -ItemType File -Path $review.StopFile -Force
```

Chờ terminal báo dọn xong và `Original business database is unchanged`. Phiên `--serve` tự kết thúc sau tối đa 30 phút; chuẩn bị lại phiên nếu cần thời gian dài hơn. Hướng dẫn cấu hình SQL và chạy Visual Studio nằm trong [HuongDanChay.md](HuongDanChay.md).

## 4 Mở tệp nào khi được hỏi về mã nguồn

Các đường dẫn ứng dụng dưới đây tính từ thư mục `QLCafeXML/`.

| Nội dung được hỏi | Tệp hoặc phương thức cần mở | Ý chính cần giải thích |
|---|---|---|
| Bàn đang phục vụ vào hóa đơn nào | `Controllers/InvoicesController.cs` — `ForTable` | Tìm hóa đơn Chưa thanh toán theo mã bàn; có thì mở chi tiết, chưa có thì chuyển đến màn hình chọn bàn |
| Tạo hóa đơn và tránh mở trùng | `Services/InvoiceService.cs` — `Create` | Transaction Serializable; kiểm tra bàn và hóa đơn đang mở; tạo hóa đơn rồi chiếm bàn |
| Tính tổng, sửa số lượng | `InvoiceService.cs` — `SetLine`, `Recalculate` | Kiểm tra hóa đơn đang mở; thành tiền bằng số lượng nhân đơn giá; tổng bằng SUM chi tiết |
| Giữ đơn giá cũ | `InvoiceService.cs` — `SetLine` | Dòng món đã có dùng lại `DonGia` trong chi tiết thay vì lấy giá mới của menu |
| Bỏ món | `InvoiceService.cs` — `RemoveLine` | Kiểm tra trạng thái, xóa đúng dòng, tính lại tổng trong cùng transaction |
| Chuyển bàn và nhân viên | `InvoiceService.cs` — `ChangeHeader` | Kiểm tra bàn mới; giải phóng bàn cũ, chiếm bàn mới, cập nhật header; có lỗi thì rollback |
| Bắt buộc nhập tiền mặt | `InvoicesController.cs` — `Finish` | Luồng HTTP từ chối bỏ trống tiền khách khi thanh toán Tiền mặt |
| Kiểm tra tiền và ghi thanh toán | `InvoiceService.cs` — `Finish` | Tổng phải lớn hơn 0; phương thức hợp lệ; tiền được cung cấp phải hợp lệ và đủ với Tiền mặt; ghi ngày thu và giải phóng bàn |
| Khóa sửa hóa đơn | `InvoiceService.cs` — `CheckOpen` | Chỉ hóa đơn Chưa thanh toán được sửa; server kiểm tra độc lập với việc ẩn nút trên view |
| Ai được xóa hóa đơn | `InvoicesController.cs` — `Delete`; `InvoiceService.cs` — `Delete` | Controller yêu cầu Admin; service chỉ cho xóa hóa đơn Đã hủy |
| Bản in từ dữ liệu mới nhất | `InvoicesController.cs` — `Receipt`; `XSLT/HoaDon.xslt` | Snapshot SQL → `GetXml()` → dịch vụ XSLT với tham số mã hóa đơn → HTML |
| Tiền thừa và tương tác | `Views/Invoices/Detail.cshtml`; `wwwroot/js/site.js` — `updateChange` | JavaScript hiển thị tiền thừa/thiếu; view đã thanh toán tính tiền thừa từ dữ liệu lưu |
| Ảnh món và giao diện | `Models/CafeImages.cs`; `Views/Catalog`; `Views/Shared/_Layout.cshtml`; `wwwroot/css/cafe-theme.css` | Ánh xạ ảnh cục bộ, hiển thị danh mục và bố cục dùng chung |
| Bộ kiểm tra nghiệp vụ | `tools/ServingFlowVerification/Program.cs` từ gốc repo | Gọi HTTP vào MVC thật, kiểm tra dữ liệu SQL thử và đối chiếu dữ liệu gốc |

**Cách giải thích ngắn về MVC:** “View hiển thị và gửi yêu cầu; controller nhận và điều phối; service kiểm tra nghiệp vụ rồi thao tác dữ liệu. Em không dựa riêng vào JavaScript để quyết định một hóa đơn có được thanh toán hay không.”

## 5 Kết quả thực hiện và kiểm thử để đưa vào báo cáo

| Hạng mục đã chạy ngày 17/12/2026 | Kết quả | Cách mô tả khi nói |
|---|---:|---|
| Build Debug và Release ứng dụng | 0 lỗi, 0 cảnh báo | Mã nguồn biên dịch thành công |
| Cú pháp `wwwroot/js/site.js` | Đạt | Kiểm tra cú pháp; chưa thay thế kiểm tra tương tác trình duyệt |
| ServingFlowVerification | 40 đạt, 0 lỗi | Kiểm tra luồng hóa đơn trên SQL/MVC thật và database thử riêng |
| Check-DrinkNavigation | 94 đạt, 0 lỗi | Kiểm tra điều hướng 15 món, phân trang, nhóm và sắp xếp qua SQL/DOM/XDocument |
| Smoke-Http | 35 đạt, 0 lỗi | Kiểm tra render trang, tài nguyên, giao diện theo trạng thái và CSRF |
| HttpVerification | 44 đạt, 0 lỗi | Kiểm tra MVC trong bộ nhớ, dùng SQL fixture chỉ đọc |

Không cộng các nhóm thành số chức năng độc lập vì có phạm vi giao nhau. Nhật ký lượt kiểm tra phục vụ đã xác minh nằm ở `artifacts/hoang-serving/489a23dfb3e341b9b5c088a4b70ce501/`; artifacts là dữ liệu cục bộ, không được đưa vào Git.

Hai ví dụ sửa lỗi có thể trình bày khi được hỏi về đóng góp gần nhất:

1. **Tiền mặt bỏ trống:** bổ sung kiểm tra tại controller để không tự hoàn tất thanh toán khi người dùng chưa nhập tiền khách; cập nhật yêu cầu nhập trên giao diện và kiểm thử HTTP.
2. **Ngày lọc cuối giới hạn:** tái hiện HTTP 500 ở `/Invoices?to=9999-12-31`; thay phép cộng một ngày bằng so sánh phần ngày trực tiếp; bổ sung kiểm thử hồi quy cùng các ca đầu vào sai và rollback.

**Phân biệt kết quả đã kiểm tra:** bản in HTML/XSLT và số tiền đã được kiểm tra; máy in vật lý chưa được kiểm chứng. Chuyển khoản là ghi nhận của nhân viên, chưa tích hợp ngân hàng. JavaScript và responsive đã có kiểm tra trình duyệt tự động riêng; kết quả HTTP không thay thế kiểm tra này. Ảnh minh chứng và video nằm ngoài phạm vi theo yêu cầu cập nhật.

## 6 Câu hỏi bảo vệ thường gặp và trả lời mẫu

### Câu 1 Phần em phụ trách có liên quan gì đến XML

> Luồng phục vụ lưu dữ liệu trong SQL. Khi in hóa đơn, em lấy snapshot SQL và chuyển thành XML trong bộ nhớ, sau đó dùng mẫu `HoaDon.xslt` để tạo HTML. Đây là chỗ phần nghiệp vụ của em sử dụng XML và XSLT; dịch vụ chuyển đổi chung được tích hợp với phần của bạn Tài.

### Câu 2 Vì sao cần kiểm tra ở server khi JavaScript đã tính tiền

> JavaScript giúp người dùng xem tiền thừa hoặc số tiền thiếu ngay. Dữ liệu gửi lên vẫn có thể sai hoặc bị sửa, nên server kiểm tra lại trạng thái hóa đơn, tổng tiền, phương thức và tiền khách trước khi lưu.

### Câu 3 Hai nhân viên cùng mở một bàn thì xử lý thế nào

> Việc tạo hóa đơn dùng transaction Serializable và khóa kiểm tra bàn, hóa đơn đang mở. Database còn có unique index cho mỗi bàn đang có hóa đơn Chưa thanh toán. Nếu xảy ra cạnh tranh, yêu cầu không hợp lệ bị từ chối; người dùng tải lại để xem hóa đơn đang tồn tại.

### Câu 4 Vì sao phải dùng transaction khi chuyển bàn

> Chuyển bàn gồm nhiều cập nhật: trả bàn cũ, chiếm bàn mới và đổi thông tin hóa đơn. Transaction giúp các bước cùng thành công hoặc cùng rollback. Em đã kiểm tra trường hợp nhân viên mới không tồn tại thì cả hai trạng thái bàn và hóa đơn đều giữ nguyên.

### Câu 5 Thay đổi giá món có làm đổi hóa đơn đang phục vụ không

> Mỗi dòng chi tiết lưu đơn giá lúc gọi. Khi sửa số lượng hoặc cộng vào dòng món đã có, service dùng lại đơn giá đã lưu. Khi gọi món vào một hóa đơn mới, giá được lấy theo thực đơn lúc đó.

### Câu 6 Tổng tiền và tiền thừa được tính ở đâu

> Thành tiền dòng món bằng số lượng nhân đơn giá. Server tính tổng bằng SUM thành tiền chi tiết. Khi nhập tiền mặt, JavaScript xem trước tiền thừa; sau thanh toán, view và bản in lấy tiền khách đã lưu trừ tổng tiền. Ví dụ tổng 65.000, nhận 100.000 thì thừa 35.000 đồng.

### Câu 7 Có thể thanh toán hóa đơn rỗng hoặc nhập số tiền âm không

> Không thể thanh toán hóa đơn có tổng tiền bằng 0. Tiền khách được cung cấp phải không âm, không có phần lẻ và nằm trong giới hạn lưu trữ. Luồng HTTP thanh toán tiền mặt còn yêu cầu nhập số tiền; nếu thiếu tiền, hóa đơn vẫn mở và bàn chưa được giải phóng.

### Câu 8 Sau thanh toán có sửa hoặc xóa hóa đơn được không

> Không. View ẩn biểu mẫu sửa, còn service kiểm tra trạng thái và từ chối sửa lại. Thao tác xóa yêu cầu vai trò Admin và chỉ áp dụng với hóa đơn Đã hủy; Admin cũng không xóa được hóa đơn đã thanh toán.

### Câu 9 In hóa đơn mới có cần xuất tệp XML trước không

> Không cần. `Receipt` lấy snapshot SQL hiện tại và gọi `GetXml()` trực tiếp. XML được tạo trong bộ nhớ rồi đưa vào XSLT, nên không phụ thuộc vào độ mới của tệp `QLCAFE.xml` trên đĩa.

### Câu 10 Mẫu XSLT chọn đúng hóa đơn và món như thế nào

> Controller truyền mã hóa đơn vào tham số `Data`. Mẫu chọn `HoaDon` có `MaHD` tương ứng, rồi lấy các `ChiTietHoaDon` cùng mã. Tên món được tra theo `MaMon`, bàn và nhân viên cũng được tra theo các mã liên quan trong XML.

### Câu 11 Phân quyền và CSRF nằm ở đâu

> `InvoicesController` yêu cầu đăng nhập bằng `[Authorize]`; action xóa yêu cầu vai trò Admin. Các action ghi dữ liệu dùng POST và xác thực antiforgery token. Cấu hình tài khoản, cookie và phân quyền chung thuộc nền tảng tích hợp của nhóm, em sử dụng trong module hóa đơn.

### Câu 12 Em chứng minh kiểm thử không ảnh hưởng dữ liệu thật thế nào

> Công cụ tạo database có tên riêng cho lượt thử và cấu hình ứng dụng chạy vào database đó. Nó đối chiếu snapshot sáu bảng nghiệp vụ của database gốc trước và sau; XML chính cũng được so sánh byte. Sau kiểm tra, database thử được dọn và dữ liệu nghiệp vụ gốc giữ nguyên.

### Câu 13 Vì sao ngày lập và ngày thanh toán là hai thông tin khác nhau

> Ngày lập là lúc mở hóa đơn; ngày thanh toán là lúc thu tiền. Doanh thu đã thu cần gắn với ngày thanh toán, nhất là khi mở bàn và thu tiền qua hai ngày khác nhau. Thời gian hiện tại được lấy theo múi giờ Việt Nam qua `CafeClock`.

### Câu 14 Em có kiểm chứng ngân hàng tự nhận tiền và máy in thật chưa

> Chưa có tích hợp ngân hàng tự nhận hoặc đối soát tiền. Chuyển khoản hiện là lựa chọn ghi nhận sau khi nhân viên xác nhận. Em đã kiểm tra HTML bản in và dữ liệu hóa đơn; việc in trên máy in vật lý cần kiểm chứng thêm với đúng khổ giấy và driver.

## 7 Lời nói rút gọn khi chỉ có khoảng bốn mươi giây

> Em là Trần Nhật Hoàng, phụ trách bàn phục vụ, hóa đơn, thanh toán và giao diện. Khi mở bàn, hệ thống tạo hóa đơn đang phục vụ. Em gọi hai cà phê đen và một cà phê sữa, tổng 65.000 đồng. Giá được giữ lúc gọi và tổng được tính lại tại server. Khách đưa 100.000 đồng thì tiền thừa là 35.000 đồng. Thanh toán ghi thời điểm thu tiền, khóa sửa hóa đơn và trả bàn về Trống. Bản in lấy SQL mới nhất, tạo XML trong bộ nhớ rồi chuyển bằng XSLT, không cần xuất XML trước.

Trong bản ngắn, chuẩn bị sẵn `OpenInvoice` tổng 65.000đ. Chỉ trình bày chi tiết món, nhập tiền khách, hoàn tất thanh toán rồi mở bản in. Tốc độ nói và thao tác cần tập thực tế để vừa thời gian được giao.

## 8 Phiếu ôn nhanh trước khi trình bày

- **Nhiệm vụ:** Bàn phục vụ, hóa đơn, thanh toán, giao diện và mẫu bản in hóa đơn.
- **Luồng:** Mở bàn → gọi món → tính tổng → nhận tiền → thanh toán → giải phóng bàn → bản in.
- **Phép tính:** 2 × 20.000 + 25.000 = 65.000đ; 100.000 − 65.000 = 35.000đ.
- **Nguyên tắc:** Chỉ sửa hóa đơn đang mở; server kiểm tra lại; các cập nhật liên quan nằm trong transaction.
- **XML:** Snapshot SQL → XML trong bộ nhớ → `HoaDon.xslt` → HTML bản in.
- **Tệp nhớ tên:** `InvoicesController.cs`, `InvoiceService.cs`, `Detail.cshtml`, `HoaDon.xslt`, `site.js`.
- **Minh chứng:** 40 luồng, 94 điều hướng, 35 smoke, 44 MVC; trình bày riêng từng bộ.
- **Giới hạn:** Chưa đối soát ngân hàng tự động; chưa kiểm chứng máy in vật lý. Ảnh minh chứng và video nằm ngoài phạm vi được yêu cầu.

## Tài liệu đối chiếu

- [Bàn giao phần Hoàng](BanGiaoNhatHoang.md).
- [Rà soát Git và kết quả kiểm thử](RaSoatGit_20261217.md).
- [Hướng dẫn chạy](HuongDanChay.md).
- [Kịch bản nghiệp vụ chi tiết](KichBanNghiepVu.md).
- [Controller hóa đơn](../../QLCafeXML/Controllers/InvoicesController.cs).
- [Service hóa đơn](../../QLCafeXML/Services/InvoiceService.cs).
- [Mẫu XSLT hóa đơn](../../QLCafeXML/XSLT/HoaDon.xslt).
