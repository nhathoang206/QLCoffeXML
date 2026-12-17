# Kết quả kiểm tra phân hệ XML

| Bộ kiểm tra | Kết quả | Phạm vi |
| --- | ---: | --- |
| Build .NET 10 Release | 0 lỗi, 0 cảnh báo | Ứng dụng MVC và Razor |
| `Verification` | 20 đạt, 0 lỗi | Dữ liệu mẫu, DOM, XDocument, phiên bản, sao lưu/phục hồi, XSD, XPath, LINQ, XSLT |
| `Check-XmlErrors.ps1` | 9 đạt, 0 lỗi | Nhóm ca lỗi chạy lại từ `Verification`, gồm ghi đồng thời và nguồn XML khi SQL không kết nối được |
| `HttpVerification` | 44 đạt, 0 lỗi | MVC trong bộ nhớ với fixture SQL chỉ đọc, có phân quyền, CSRF, upload và các trang XML |
| `SqlVerification` | 51 đạt, 0 lỗi | SQL Server cục bộ và HTTP thật, gồm xuất XML, xem trước, gộp, đồng bộ toàn bộ và rollback |
| `UpgradeVerification` | 48 đạt, 0 lỗi | Migration V2, phát hiện SQL thay đổi sau xem trước, bản sao SQL và nhật ký trong giao dịch |

Các ca SQL chạy trên cơ sở dữ liệu mẫu được tạo riêng cho lần kiểm thử và được dọn sau khi chạy. Ca mất kết nối SQL kiểm tra đường đọc XML trực tiếp và nguồn XML tại controller bằng danh tính Admin giả lập. Phiên đăng nhập của ứng dụng vẫn cần SQL để xác thực tài khoản.

## Lệnh chạy lại

Tại thư mục gốc của kho mã:

```powershell
dotnet build QLCafeXML -c Release
dotnet run --project tools/Verification -c Release
dotnet run --project tools/HttpVerification -c Release
powershell -NoProfile -ExecutionPolicy Bypass -File tools/Check-XmlErrors.ps1
```

Để chạy hai bộ kiểm thử SQL, cấu hình kết nối đến một QLCAFE V2 dùng cho phát triển, bằng tài khoản có quyền tạo và dọn cơ sở dữ liệu kiểm thử. Hai công cụ tạo database của riêng chúng và đối chiếu dữ liệu của database cấu hình trước và sau khi chạy.

```powershell
dotnet run --project tools/SqlVerification
dotnet run --project tools/UpgradeVerification
```

[Kịch bản demo và mô tả cài đặt](HoanThienDoAnXML.md)
