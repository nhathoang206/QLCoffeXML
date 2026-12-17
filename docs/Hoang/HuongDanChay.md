# Hướng dẫn chạy QLCafeXML cho phần Nhật Hoàng

Mã giao diện, bàn phục vụ, hóa đơn và thanh toán nằm trong nhánh `Nhat-Hoang` của kho `https://github.com/nhathoang206/QLCoffeXML.git`.

**Điều kiện áp dụng:** Nhánh riêng này chỉ chứa tệp của Hoàng. Phải tích hợp solution/project, model, SQL, tài khoản và dịch vụ XML của nhóm trước khi dùng các lệnh restore/build/run bên dưới. Chạy từ thư mục chứa `QLCafeXML.slnx` của bản đã tích hợp.

## 1. Chuẩn bị và lấy mã

Cần .NET SDK 10, SQL Server đang chạy và quyền truy cập database. Visual Studio cần hỗ trợ dự án .NET 10; có thể dùng dòng lệnh nếu IDE chưa hỗ trợ.

Trên máy mới, clone vào thư mục trống:

```powershell
git clone --branch Nhat-Hoang https://github.com/nhathoang206/QLCoffeXML.git
cd QLCoffeXML
dotnet --version
git status --short --branch
git remote -v
# Sau khi nhóm đã tích hợp đủ nền tảng:
dotnet restore QLCafeXML
```

Bản bàn giao mới dùng remote `origin` trỏ `QLCoffeXML.git`. Không dùng remote `nhom` của thư mục dự án nguồn để đẩy nhầm sang kho cũ.

## 2. Cấu hình SQL riêng trên máy

Tạo `QLCafeXML/appsettings.Local.json` bằng trình soạn thảo. Với SQL Server trên Windows có hỗ trợ xác thực tài khoản Windows, dùng mẫu sau và sửa tên server cho đúng máy:

```json
{
  "ConnectionStrings": {
    "QLCAFE": "Server=localhost;Database=QLCAFE;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"
  }
}
```

Mẫu trên dành cho SQL cục bộ có chứng thư tự ký. Với môi trường triển khai thực tế, dùng chứng thư hợp lệ và cấu hình kết nối do người quản trị cung cấp. Nếu SQL dùng tài khoản riêng, tự nhập chuỗi kết nối hợp lệ vào tệp local; không chép tệp local của người khác lên kho.

```powershell
git check-ignore QLCafeXML/appsettings.Local.json
```

Ứng dụng cũng đọc biến môi trường `ConnectionStrings__QLCAFE`. Biến môi trường có thể ghi đè giá trị trong tệp local; kiểm tra thiết lập của máy nếu ứng dụng kết nối sai database. Không in chuỗi kết nối chứa mật khẩu vào ảnh hoặc nhật ký chia sẻ.

## 3. Chuẩn bị database

Nếu đã có `QLCAFE`, nâng cấp bằng công cụ hiện có:

```powershell
dotnet run --project tools/DatabaseSetup -- --upgrade
```

Nếu máy mới chưa có `QLCAFE`, dùng:

```powershell
dotnet run --project tools/DatabaseSetup -- --create
```

Công cụ `--create` kiểm tra database đã tồn tại trước khi tạo, bỏ phần DROP DATABASE của SQL gốc và áp dụng migration V2. Không chạy nguyên tệp `Quanlyquancafe.sql` trên database đang có dữ liệu vì đầu tệp có lệnh xóa database. Migration thay đổi cấu trúc và chuyển mật khẩu cũ sang hash; đọc kết quả công cụ trước khi mở ứng dụng.

## 4. Chạy ứng dụng

Visual Studio: mở `QLCafeXML.slnx`, chọn dự án `QLCafeXML` làm Startup Project, chọn **IIS Express**, nhấn **F5**. URL HTTP đang cấu hình: `http://localhost:63446`.

Dòng lệnh:

```powershell
dotnet run --project QLCafeXML --launch-profile http
```

URL của profile `http`: `http://localhost:5109`. Nếu cổng bận, dùng một cổng khác và tắt launch profile:

```powershell
dotnet run --project QLCafeXML --no-launch-profile -- --urls http://localhost:5110
```

Tài khoản demo trong database mới từ SQL mẫu là `admin` / `12345`; database đang sử dụng có thể đã đổi mật khẩu. V2 đăng nhập qua `AccountSecurityService.Authenticate` và kiểm tra hash bằng `PasswordHasher`; không mô tả đăng nhập V2 như gọi trực tiếp `sp_DangNhap`.

## 5. Kiểm tra phần phục vụ trên dữ liệu tách biệt

```powershell
dotnet run --project tools/ServingFlowVerification
```

Đây là cách chạy được khuyến nghị để kiểm chứng luồng ghi dữ liệu. Công cụ cần quyền tạo và xóa database trên SQL Server đang cấu hình. Nó tự tạo database có tên `QLCafe_HoangVerify_<GUID>`, dùng ứng dụng MVC thật và đăng nhập cookie thật. XML, schema, XSLT và khóa của lần chạy được đặt dưới `artifacts/hoang-serving/<GUID>/`; tài nguyên CSS/JS/ảnh đọc từ dự án. Database thử được dọn trong `finally`, rồi so sánh snapshot sáu bảng nghiệp vụ gốc.

Công cụ tự chạy hai script của Hoàng:

- `Check-DrinkNavigation.ps1`: duyệt toàn bộ trang, đủ 15 món ở từng nguồn SQL, DOM, XDocument; kiểm tra chi tiết, nhóm và thứ tự giá qua các trang.
- `Smoke-Http.ps1`: trang đăng nhập, yêu cầu xác thực, dashboard, bàn, hóa đơn, thực đơn, bản in, CSRF và tài nguyên giao diện. Bộ smoke không ghi thay đổi nghiệp vụ; POST kiểm tra thiếu token phải bị từ chối.

Để giữ máy chủ dữ liệu thử phục vụ kiểm tra trực quan:

```powershell
dotnet run --project tools/ServingFlowVerification -- --serve
```

Sau khi thấy `READY FOR UI REVIEW`, mở URL công cụ in ra; dùng tài khoản demo trên database thử. Thông tin URL, hóa đơn đã thanh toán, hóa đơn đang mở và đường dẫn `StopFile` nằm trong `artifacts/hoang-serving/latest.json`. Đây là metadata, không chứa chuỗi kết nối.

Khi xem xong, mở một PowerShell khác ở thư mục dự án:

```powershell
$review = Get-Content -Raw artifacts/hoang-serving/latest.json | ConvertFrom-Json
New-Item -ItemType File -Path $review.StopFile -Force
```

Chờ terminal kiểm thử in kết quả cuối cùng, gồm `Original business database is unchanged`. Máy chủ cũng tự kết thúc sau tối đa 30 phút ở chế độ `--serve`. Không dùng Stop Debugging/kill tiến trình công cụ để kết thúc bình thường, vì có thể làm gián đoạn dọn database thử.

Chỉ khi cần chạy riêng trên máy chủ demo đã chuẩn bị, dùng:

```powershell
powershell -NoProfile -File tools/Check-DrinkNavigation.ps1 -BaseUrl http://localhost:5109
powershell -NoProfile -File tools/Smoke-Http.ps1 -BaseUrl http://localhost:5109 -PaidInvoice HD001
```

Hai lệnh riêng mặc định dùng tài khoản demo và kỳ vọng dữ liệu mẫu. Nếu thông tin hoặc mã hóa đơn của máy khác, truyền đúng tham số; không dùng các giả định mẫu để kết luận database thực tế bị lỗi.

## 6. Xử lý lỗi thường gặp

| Biểu hiện | Cách kiểm tra |
|---|---|
| `NETSDK1045` hoặc không nhận `net10.0` | Kiểm tra `dotnet --version`, cài SDK hỗ trợ .NET 10, cập nhật IDE phù hợp. |
| Restore không kết nối NuGet | Kiểm tra mạng/proxy và khả năng truy cập nguồn cấu hình trong `NuGet.Config`. |
| Trang đăng nhập mở nhưng không vào được | Kiểm tra SQL Server, tệp local, database và chạy `DatabaseSetup -- --upgrade`; không ghi mật khẩu vào báo cáo lỗi. |
| Công cụ thử báo thiếu quyền tạo database | Dùng SQL Server thử có quyền phù hợp; không đổi tên database vận hành thành database thử. |
| IIS Express và `dotnet run` khác cổng | Dùng URL tương ứng profile ở mục 4. |
| HTTP 429 khi thử đăng nhập nhiều lần | Chờ hết cửa sổ giới hạn một phút trước khi thử lại. |
| Bản in không ra giấy 80 mm | Chọn đúng máy in/khổ giấy 80 mm và tắt header/footer trong hộp thoại in; CSS dùng bề rộng nội dung 74 mm với lề 3 mm. |

Kiểm tra bằng HTTP chưa thay thế việc thử JavaScript, responsive, máy in vật lý hoặc xác nhận giao dịch ngân hàng.

## 7 Kiểm tra JavaScript và responsive

Sau khi dựng đủ bản tích hợp và chạy ServingFlowVerification ở chế độ `--serve`, dùng [công cụ UiVerification](../../tools/UiVerification/README.md). Công cụ đã chạy 66 ca đạt trên Chrome và 66 trên Edge, ở các độ rộng 320/390/768/1024/1440 px, không lưu ảnh hoặc video. Các ca kiểm tra tương tác JS và bố cục tự động bổ sung cho HTTP; không xác nhận máy in vật lý hoặc đối soát ngân hàng.

Theo yêu cầu mới, ảnh minh chứng và video không cần bàn giao. [Kết quả hoàn thiện nhiệm vụ](HoanThanhNhiemVu_20261217.md).
