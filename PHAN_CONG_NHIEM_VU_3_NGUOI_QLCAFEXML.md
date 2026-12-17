# Phân tích Nhiệm vụ & Kế hoạch Đẩy Source Code GitHub (Nhóm 3 Người) — QLCafeXML

> Tài liệu này chia toàn bộ source code dự án **QLCafeXML V2** (Website quản lý quán cà phê bằng **ASP.NET Core MVC .NET 10 + SQL Server + XML: XmlDocument, XDocument, XSD, XPath, LINQ, XSLT**) cho **3 thành viên** theo đúng **bảng phân chia công việc của nhóm** (`Phan_cong_3_thanh_vien.docx`) và **4 mốc thực hiện**, kèm danh sách **file source code cụ thể từng người từng giai đoạn** và quy trình Git/GitHub để đẩy code không bị xung đột (conflict).
>
> **Lưu ý**: Đây là phương án phân công đề xuất để rà soát, hoàn thiện tài liệu và bảo vệ dự án hiện có; không phải lịch sử đóng góp hay số liệu hoàn thành đã xác nhận trên GitHub.

---

## 1. Tổng quan phân vai 3 thành viên

| Thành viên | Phần phụ trách | Tệp chính | Sản phẩm báo cáo / bàn giao | Phần thuyết trình |
|---|---|---|---|---|
| **Nguyễn Đăng Thắng** (2415053122339) — *Trưởng nhóm, merge `main`* | **Nền tảng SQL, danh mục, tài khoản và tích hợp** | `CafeSchema`, `SqlCafeService`, `AccountSecurityService`, `DatabaseMigration`, `AccountController`, `AdminController`, `CatalogController` | Sơ đồ CSDL; Chương 1; phần khảo sát, phân tích và CSDL; kiểm tra phân quyền và fixture | Bài toán, CSDL và phân quyền |
| **Trần Nhật Hoàng** (2415053122115) | **Bàn phục vụ, hóa đơn, thanh toán và giao diện** | `InvoiceService`, `InvoicesController`, `Views/Invoices`, `Views/Catalog`, giao diện V3, `HoaDon.xslt` (bản in) | Luồng thanh toán 65.000 đồng, tiền thừa; ảnh giao diện; hướng dẫn chạy | Nghiệp vụ phục vụ và giao diện |
| **Nguyễn Hữu Tài** (2415141122118) | **XML, truy vấn, xác thực và báo cáo chuyển đổi** | `XmlCafeService`, `XmlLinqService`, `XmlSchemaValidator`, `XmlXPathService`, `XmlXsltService`, `XmlController`, `QLCAFE.xsd`, XSLT | Phần cài đặt XML; kiểm tra XML; kịch bản demo XML | Công nghệ XML |

**Bốn mốc thực hiện của nhóm** (tương ứng 4 giai đoạn ở mục 3):
1. Rà soát mã nguồn và dữ liệu.
2. Hoàn thiện từng module.
3. Tổng hợp báo cáo và bằng chứng kiểm thử.
4. Kiểm tra mục lục, thông tin thành viên và video trước bàn giao.

Mỗi người chịu trách nhiệm kiểm tra phần mình phụ trách và giải thích được luồng xử lý khi bảo vệ.

---

## 2. Quy ước nhánh GitHub & Quy tắc tránh Conflict

### Cấu trúc nhánh
- `main`: nhánh ổn định cuối mỗi giai đoạn (chỉ merge qua Pull Request sau khi `dotnet build` xanh).
- Nhánh cá nhân theo từng giai đoạn:
  - `thang/gd1-rasoat-nenmong`, `thang/gd2-sql-taikhoan-danhmuc`, `thang/gd3-baocao-kiemthu`, `thang/gd4-ban-giao`
  - `hoang/gd1-rasoat-giaodien`, `hoang/gd2-hoadon-giaodien`, `hoang/gd3-baocao-kiemthu`, `hoang/gd4-ban-giao`
  - `tai/gd1-rasoat-xml`, `tai/gd2-xml-module`, `tai/gd3-baocao-kiemthu`, `tai/gd4-ban-giao`

### Quy tắc xử lý file dùng chung (Shared Files)
Các tệp dùng chung **được trao đổi trước khi sửa** và chạy kiểm tra trước khi hợp nhất. Chỉ có 6 file đầu mối:

| # | File dùng chung | Chủ sở hữu | Người thêm phần của mình (sau khi chủ sở hữu merge) |
|---|---|---|---|
| 1 | `QLCafeXML/Program.cs` | Thắng | Hoàng, Tài chỉ thêm đăng ký DI (nếu cần) |
| 2 | `QLCafeXML/Models/CafeSchema.cs` *(Entity/Field + ViewModel)* | Thắng | Hoàng thêm ViewModel giao diện nếu cần |
| 3 | `QLCafeXML/Services/SqlCafeUpgradeService.cs` *(partial `SqlCafeService`)* | Thắng | Tài thêm `PreviewImport` / `NormalizeLegacyPayments` |
| 4 | `QLCafeXML/Controllers/CatalogController.cs` | Thắng | Tài nối nhánh `source=xml`; Hoàng dùng `Views/Catalog` |
| 5 | `QLCafeXML/Views/Shared/_Layout.cshtml` | Hoàng | Thắng thêm menu Quản trị/Tài khoản; Tài thêm menu XML/Báo cáo |
| 6 | `QLCafeXML/wwwroot/css/cafe-theme.css` | Hoàng | Thắng, Tài chỉ thêm style trang của mình |

**Nguyên tắc**: Ở cuối mỗi giai đoạn, **Thắng merge trước**, sau đó **Hoàng pull `main` → thêm phần của mình vào file đầu mối → tạo PR**, cuối cùng **Tài pull `main` → thêm phần của mình → tạo PR**. Nhờ vậy mỗi người chỉ thêm vài dòng vào file đầu mối và không đè code nhau.

**Ranh giới giữa các phân hệ**:
- Tài cung cấp `XmlCafeService.List/Save/Delete(…, engine)` và `XmlXsltService.Transform(...)` → Thắng (Catalog) và Hoàng (bản in hóa đơn) chỉ **gọi**, không sửa nội dung.
- Thắng cung cấp `SqlCafeService.Snapshot()/Import(...)`, `[Authorize]`, `AccountIdentity` và `WriteAudit` → Hoàng, Tài chỉ **gọi**.
- Hoàng sở hữu `HoaDon.xslt`; Tài sở hữu `ThucDon.xslt`, `NhanVien.xslt` và dịch vụ chuyển đổi.

> **Lưu ý khi đẩy GitHub**: thư mục `QLCafeXML/tài liệu Công Nghệ XML/` có nhiều PDF lớn (file lớn nhất ~10 MB) và ảnh menu `.png` ~2 MB/ảnh. Nên dùng **Git LFS** cho `*.pdf`, `*.png` hoặc chỉ đẩy ảnh `.webp`. `.gitignore` đã loại `docs/pdf-*.pdf`, `appsettings.Local.json`, `App_Data/Keys/`, `XMLData/Backups/`.

---

## 3. Phân chia công việc & Source code theo từng giai đoạn

---

### GIAI ĐOẠN 1: Rà soát mã nguồn và dữ liệu (Tuần 1–2)

#### Nguyễn Đăng Thắng — Khởi tạo repo, rà soát CSDL SQL & Schema nghiệp vụ
- **Nhiệm vụ**:
  - Khởi tạo repo, solution, project ASP.NET Core MVC .NET 10, cấu hình `Program.cs`.
  - Rà soát CSDL `QLCAFE` (7 bảng: `TaiKhoan`, `NhanVien`, `LoaiMon`, `Mon`, `Ban`, `HoaDon`, `ChiTietHoaDon`), vẽ **sơ đồ CSDL**.
  - Rà soát `CafeSchema` (Entity/Field), `CafeIntegrity` và lớp `SqlCafeService`.
  - Bắt đầu **Chương 1** và phần **khảo sát, phân tích, CSDL** của báo cáo.
- **Nhánh Git**: `thang/gd1-rasoat-nenmong`
- **Source code đẩy lên GitHub**:
  - **Root & Cấu hình**:
    - `.gitignore`, `.gitattributes`, `.editorconfig`, `.dockerignore`, `NuGet.Config`, `QLCafeXML.slnx`
    - `QLCafeXML/QLCafeXML.csproj`, `QLCafeXML/Dockerfile`
    - `QLCafeXML/appsettings.json`, `QLCafeXML/appsettings.Development.json`, `QLCafeXML/Properties/launchSettings.json`
    - `QLCafeXML/Program.cs`
  - **CSDL & Dịch vụ SQL**:
    - `QLCafeXML/tài liệu Công Nghệ XML/Quanlyquancafe.sql`
    - `QLCafeXML/Models/CafeSchema.cs`
    - `QLCafeXML/Services/CafeIntegrity.cs`
    - `QLCafeXML/Services/SqlCafeService.cs`
    - `QLCafeXML/Services/CafeClock.cs`
    - `QLCafeXML/Services/UiErrors.cs` *(CafeExceptionFilter)*
  - **Công cụ**:
    - `tools/DbProbe/DbProbe.csproj`, `tools/DbProbe/Program.cs`
    - `tools/SqlSyntax/SqlSyntax.csproj`, `tools/SqlSyntax/Program.cs`
  - **Báo cáo** *(file mới, đặt trong `docs/`)*: sơ đồ CSDL, Chương 1, khảo sát – phân tích – CSDL.
- **Commit gợi ý**: `feat(nen-mong): khoi tao solution, rasoat CSDL QLCAFE, CafeSchema va SqlCafeService`

#### Trần Nhật Hoàng — Rà soát khung giao diện, ảnh & tài nguyên tĩnh
- **Nhiệm vụ**:
  - Rà soát khung giao diện dùng chung (`_Layout`, theme cà phê, icon, Bootstrap/jQuery) và trang lỗi.
  - Rà soát bộ ảnh đồ uống (ánh xạ `HinhAnh` → ảnh cục bộ qua `CafeImages`), dashboard và trang hướng dẫn.
- **Nhánh Git**: `hoang/gd1-rasoat-giaodien`
- **Source code đẩy lên GitHub**:
  - `QLCafeXML/Views/_ViewImports.cshtml`, `Views/_ViewStart.cshtml`
  - `QLCafeXML/Views/Shared/_Layout.cshtml`, `_Layout.cshtml.css`, `Problem.cshtml`, `_Pager.cshtml`
  - `QLCafeXML/Views/Home/Index.cshtml`, `Guide.cshtml`
  - `QLCafeXML/Controllers/HomeController.cs`
  - `QLCafeXML/Models/CafeImages.cs`
  - `QLCafeXML/wwwroot/css/cafe-theme.css`, `site.css`
  - `QLCafeXML/wwwroot/js/site.js`
  - `QLCafeXML/wwwroot/favicon.ico`, `wwwroot/images/icons.svg`
  - `QLCafeXML/wwwroot/images/menu/*.png`, `*.webp`, `placeholder.svg`
  - `QLCafeXML/wwwroot/images/cafe-hero.png`, `cafe-hero.webp`, `QLCafeXML/anh1.png`
  - `QLCafeXML/wwwroot/lib/**` (bootstrap, jquery, jquery-validation, jquery-validation-unobtrusive)
  - `docs/Bo-anh-CafeXML.md`, `docs/CapNhatGiaoDien.md`
- **Commit gợi ý**: `feat(giao-dien): rasoat layout, theme, bo anh do uong va dashboard`

#### Nguyễn Hữu Tài — Rà soát dữ liệu XML, XSD & tài liệu tham chiếu
- **Nhiệm vụ**:
  - Rà soát cấu trúc `QLCAFE.xml` (6 bảng nghiệp vụ; không xuất `TaiKhoan` vì chứa mật khẩu) và lược đồ `QLCAFE.xsd` (kiểu dữ liệu, `key/keyref`, độ dài, trạng thái).
  - Rà soát `XmlSchemaValidator` (XSD validation thật, có dòng lỗi) và khung đọc XML an toàn.
  - Đối chiếu tài liệu môn Công nghệ XML với mã nguồn.
- **Nhánh Git**: `tai/gd1-rasoat-xml`
- **Source code đẩy lên GitHub**:
  - `QLCafeXML/XMLData/QLCAFE.xml`
  - `QLCafeXML/Schemas/QLCAFE.xsd`
  - `QLCafeXML/Services/XmlSchemaValidator.cs`
  - `tools/Generate-XmlData.ps1`
  - `QLCafeXML/tài liệu Công Nghệ XML/**` *(trừ `Quanlyquancafe.sql` của Thắng; PDF/DOCX nên dùng Git LFS)*
  - `docs/pdf-index.txt`, `docs/pdf-1.txt` … `docs/pdf-20.txt`
  - `docs/Bai 3_Windows Forms Application with XML_V2.0.txt`, `docs/Mau bao cao.txt`, `docs/huong dan bai tap lon.txt`
  - `docs/DoiChieuTaiLieu.md`
- **Commit gợi ý**: `feat(xml-du-lieu): rasoat QLCAFE.xml, QLCAFE.xsd va XmlSchemaValidator`

---

### GIAI ĐOẠN 2: Hoàn thiện từng module (Tuần 3–6)

#### Nguyễn Đăng Thắng — Module Tài khoản, Phân quyền, Danh mục & Nâng cấp CSDL
- **Nhiệm vụ**:
  - **Tài khoản & phân quyền**: đăng nhập Cookie Authentication qua `sp_DangNhap`, phân quyền `Admin`/nhân viên, giới hạn 10 lượt đăng nhập/phút theo IP, xác thực phiên cookie; quản lý tài khoản (tạo/sửa, liên kết nhân viên, khóa/mở khóa), đổi mật khẩu (8–100 ký tự, có chữ và số), băm bằng `PasswordHasher`, thu hồi phiên cũ, bảo vệ quản trị viên cuối cùng.
  - **Danh mục**: `CatalogController` (danh sách, lọc, chi tiết, thêm/sửa/xóa chỉ Admin) cho Thực đơn, Loại món, Bàn, Nhân viên; phân trang SQL `OFFSET/FETCH`.
  - **Nâng cấp CSDL V2**: `SchemaVersions`, `AuditLog`, `DataBackups`, index/ràng buộc; chuyển mật khẩu cũ sang hash; sao lưu trước nâng cấp; Nhật ký thay đổi và Sao lưu SQL.
  - **Tích hợp**: nối `SqlCafeService` với Hoàng (hóa đơn) và Tài (xuất/nhập XML).
- **Nhánh Git**: `thang/gd2-sql-taikhoan-danhmuc`
- **Source code đẩy lên GitHub**:
  - `QLCafeXML/Controllers/AccountController.cs`
  - `QLCafeXML/Controllers/AdminController.cs`
  - `QLCafeXML/Controllers/CatalogController.cs`
  - `QLCafeXML/Services/AccountSecurityService.cs`
  - `QLCafeXML/Services/CafeCookieEvents.cs`
  - `QLCafeXML/Services/DatabaseMigration.cs`
  - `QLCafeXML/Services/SqlCafeUpgradeService.cs` *(`ListPage`, `Version`, `ReadSnapshot`, `WriteAudit`, `Audit`, `Backups`, `DownloadBackup`)*
  - `QLCafeXML/Services/SqlCafeService.cs` *(hoàn thiện `List`, `Save`, `Delete`, `Import`, audit)*
  - `QLCafeXML/Models/UpgradeModels.cs`
  - `QLCafeXML/Sql/UpgradeV2.sql`
  - `QLCafeXML/Views/Account/Login.cshtml`, `Password.cshtml`
  - `QLCafeXML/Views/Admin/Accounts.cshtml`, `Audit.cshtml`, `Backups.cshtml`
  - Cập nhật `QLCafeXML/Program.cs` *(Authentication, RateLimiter, Authorization, security headers, HSTS, `Database:AutoUpgrade`)*
  - `tools/DatabaseSetup/DatabaseSetup.csproj`, `tools/DatabaseSetup/Program.cs`
  - `docs/NangCapV2.md`
- **Commit gợi ý**: `feat(sql-taikhoan): dang nhap phan quyen, quan ly tai khoan, danh muc va migration V2`

#### Trần Nhật Hoàng — Module Bàn phục vụ, Hóa đơn, Thanh toán & Giao diện V3
- **Nhiệm vụ**:
  - Tạo hóa đơn theo bàn; thêm/sửa/xóa dòng món; đổi bàn/nhân viên; hoàn tất/hủy; xóa (Admin); kiểm tra hai chiều trạng thái Bàn ↔ Hóa đơn.
  - Màn hình **Bàn phục vụ**: mở đúng hóa đơn theo bàn, mở bàn trống, chọn món nhanh bằng ảnh.
  - **Thanh toán**: Tiền mặt (kiểm tra tiền khách đưa, tính **tiền thừa**) và Chuyển khoản; ghi ngày thu tiền theo múi giờ Việt Nam; hoàn thiện **luồng thanh toán 65.000 đồng**.
  - **Bản in 80 mm** từ snapshot SQL hiện tại → XML trong bộ nhớ → `HoaDon.xslt`.
  - **Giao diện V3** cho Thực đơn (`Views/Catalog`), Hóa đơn, Bàn phục vụ, Tổng quan.
- **Nhánh Git**: `hoang/gd2-hoadon-giaodien`
- **Source code đẩy lên GitHub**:
  - `QLCafeXML/Controllers/InvoicesController.cs` *(Index, Detail, Create, Line, RemoveLine, Finish, Header, Delete, Tables, ForTable, Receipt)*
  - `QLCafeXML/Services/InvoiceService.cs`
  - `QLCafeXML/Views/Invoices/Index.cshtml`, `Detail.cshtml`, `Tables.cshtml`
  - `QLCafeXML/Views/Catalog/Index.cshtml`, `Detail.cshtml`, `Edit.cshtml`, `DrinkNotFound.cshtml`
  - `QLCafeXML/XSLT/HoaDon.xslt`
  - Cập nhật `QLCafeXML/Views/Shared/_Layout.cshtml`, `QLCafeXML/wwwroot/css/cafe-theme.css`, `Views/Home/Index.cshtml` *(giao diện V3)*
  - `docs/GiaoDienV3_20261211.md`, `docs/RaSoatMenuVaChiTiet.md`
- **Commit gợi ý**: `feat(hoa-don): hoa don, ban phuc vu, thanh toan, ban in 80mm va giao dien V3`

#### Nguyễn Hữu Tài — Module XML: CRUD, LINQ, XPath, XSLT & Đồng bộ SQL ↔ XML
- **Nhiệm vụ**:
  - CRUD `QLCAFE.xml` bằng **XmlDocument (DOM)** và **XDocument (LINQ to XML)**; ghi nguyên tử, khóa phiên bản SHA256, kiểm tra XSD trước khi lưu.
  - Tìm/lọc/sắp xếp/thống kê bằng **LINQ**; biểu thức **XPath** (`//Mon[DonGia < 30000]`, `count`, `sum`…).
  - **XSLT**: chuyển XML → HTML (thực đơn, nhân viên) bằng `XslCompiledTransform` với tham số `Data`.
  - **Đồng bộ**: SQL → XML (`SqlDataAdapter` + `DataSet.WriteXml`), XML → SQL (`DataSet.ReadXml`, transaction, chế độ Gộp/Thay thế), xem trước thêm/sửa/xóa, sao lưu và phục hồi XML, cây DOM.
  - **Báo cáo LINQ** join 5 bảng (lọc theo mã hóa đơn, trạng thái, khoảng ngày; `Sum(SoLuong)`; doanh thu).
- **Nhánh Git**: `tai/gd2-xml-module`
- **Source code đẩy lên GitHub**:
  - `QLCafeXML/Services/XmlCafeService.cs`
  - `QLCafeXML/Services/XmlLinqService.cs`
  - `QLCafeXML/Services/XmlXPathService.cs`
  - `QLCafeXML/Services/XmlXsltService.cs`
  - `QLCafeXML/Controllers/XmlController.cs`
  - `QLCafeXML/Views/Xml/Index.cshtml`, `PreviewImport.cshtml`, `Report.cshtml`
  - `QLCafeXML/XSLT/ThucDon.xslt`, `NhanVien.xslt`
  - Cập nhật `QLCafeXML/Services/SqlCafeUpgradeService.cs` *(thêm `PreviewImport`, `NormalizeLegacyPayments` — sau khi Thắng merge)*
  - Cập nhật `QLCafeXML/Controllers/CatalogController.cs` *(nối nhánh `source=xml` — sau khi Thắng merge)*
  - `docs/HoanThienDoAnXML.md`
- **Commit gợi ý**: `feat(xml-module): CRUD DOM/XDocument, LINQ, XPath, XSLT va dong bo SQL-XML`

---

### GIAI ĐOẠN 3: Tổng hợp báo cáo và bằng chứng kiểm thử (Tuần 7–8)

#### Nguyễn Đăng Thắng — Kiểm tra phân quyền, fixture, kiểm thử SQL/migration & báo cáo CSDL
- **Nhiệm vụ**:
  - **Kiểm tra phân quyền** (Admin/nhân viên, CSRF, giới hạn đăng nhập) và dựng **fixture** (dữ liệu SQL giả lập chỉ đọc) cho kiểm thử HTTP.
  - Kiểm thử SQL trên database tạm `QLCAFE_Verify_<GUID>` (CRUD, hóa đơn, đồng bộ, xác thực) và migration V2 (`UpgradeVerification`); dọn database sau khi chạy.
  - Hoàn thiện **Chương 1**, khảo sát – phân tích – CSDL, sơ đồ CSDL; tổng hợp ma trận kiểm thử.
- **Nhánh Git**: `thang/gd3-baocao-kiemthu`
- **Source code đẩy lên GitHub**:
  - `tools/HttpVerification/HttpVerification.csproj`, `tools/HttpVerification/Program.cs`
  - `tools/SqlVerification/SqlVerification.csproj`, `tools/SqlVerification/Program.cs`
  - `tools/UpgradeVerification/UpgradeVerification.csproj`, `tools/UpgradeVerification/Program.cs`
  - `docs/KetQuaNangCapV2.md`, `docs/KiemThuToanDien_20261209.md`, `docs/MaTranKiemThu_20261209.csv`
  - Cập nhật báo cáo *(Chương 1, khảo sát – phân tích – CSDL, sơ đồ CSDL trong `docs/`)*
- **Commit gợi ý**: `test(phan-quyen-sql): kiem tra phan quyen, fixture, SQL/migration va hoan thien bao cao CSDL`

#### Trần Nhật Hoàng — Kiểm thử luồng phục vụ, ảnh giao diện & hướng dẫn chạy
- **Nhiệm vụ**:
  - Kiểm thử luồng phục vụ → hóa đơn → thanh toán (**65.000 đồng, tiền thừa**), điều hướng 15 món ở 3 nguồn (SQL/DOM/XDocument), route và render view qua HTTP.
  - Chụp **ảnh giao diện** minh họa báo cáo; viết **hướng dẫn chạy** (Visual Studio/IIS Express, `dotnet run`, cấu hình `appsettings.Local.json`).
- **Nhánh Git**: `hoang/gd3-baocao-kiemthu`
- **Source code đẩy lên GitHub**:
  - `tools/Check-DrinkNavigation.ps1`
  - `tools/Smoke-Http.ps1`
  - Cập nhật `README.md` *(hướng dẫn chạy)*
  - Ảnh giao diện minh họa *(thư mục ảnh trong `docs/`, file mới)*
  - Cập nhật `docs/GiaoDienV3_20261211.md`
- **Commit gợi ý**: `test(luong-phuc-vu): kiem thu hoa don 65.000d, dieu huong mon, anh giao dien va huong dan chay`

#### Nguyễn Hữu Tài — Kiểm tra XML, phần cài đặt XML & kịch bản demo XML
- **Nhiệm vụ**:
  - Kiểm tra XML: DOM, XDocument, LINQ, XPath, XSD, XSLT, đọc lại XML, phục hồi; kiểm thử lỗi (XML sai cú pháp/sai schema, SQL ngắt) chứng minh dữ liệu XML không bị thay bằng truy vấn SQL.
  - Viết **phần cài đặt XML** của báo cáo và **kịch bản demo XML** (tìm tên, lọc loại, giá dưới 30.000, XPath, XSD hợp lệ/lỗi, XSLT, xuất/nhập SQL ↔ XML, báo cáo LINQ).
- **Nhánh Git**: `tai/gd3-baocao-kiemthu`
- **Source code đẩy lên GitHub**:
  - `tools/Verification/Verification.csproj`, `tools/Verification/Program.cs`
  - `tools/Check-XmlErrors.ps1`
  - `docs/KetQuaKiemTra.md`
  - Cập nhật `docs/DoiChieuTaiLieu.md`, `docs/HoanThienDoAnXML.md` *(cài đặt XML, kịch bản demo XML)*
- **Commit gợi ý**: `test(xml): kiem tra XML/XSD/XPath/XSLT, cai dat XML va kich ban demo`

---

### GIAI ĐOẠN 4: Kiểm tra mục lục, thông tin thành viên và video trước bàn giao (Tuần 9–10)

#### Nguyễn Đăng Thắng — Hợp nhất, rà soát tổng thể & thuyết trình bài toán/CSDL/phân quyền
- **Nhiệm vụ**:
  - Kiểm tra **mục lục** báo cáo và **thông tin thành viên** (họ tên, MSSV) trước bàn giao.
  - Kiểm tra phần video thuyết trình **bài toán, CSDL và phân quyền**; chạy kiểm tra toàn bộ trước khi hợp nhất `main`; gắn tag phát hành.
- **Nhánh Git**: `thang/gd4-ban-giao`
- **Source code đẩy lên GitHub**:
  - Cập nhật `README.md` *(liên kết tài liệu, kết quả kiểm thử)*
  - `PHAN_CONG_NHIEM_VU_3_NGUOI_QLCAFEXML.md` *(file này)*
  - Mục lục và thông tin thành viên trong báo cáo `docs/`
- **Commit gợi ý**: `docs(ban-giao): ra soat muc luc, thong tin thanh vien va hop nhat ban giao`

#### Trần Nhật Hoàng — Kiểm tra phần giao diện & thuyết trình nghiệp vụ phục vụ
- **Nhiệm vụ**:
  - Kiểm tra ảnh giao diện, hướng dẫn chạy và phần video thuyết trình **nghiệp vụ phục vụ và giao diện** (bàn → hóa đơn → thanh toán → bản in).
  - Chạy lại `Smoke-Http.ps1`, `Check-DrinkNavigation.ps1` trước khi hợp nhất.
- **Nhánh Git**: `hoang/gd4-ban-giao`
- **Source code đẩy lên GitHub**:
  - Cập nhật `README.md` *(hướng dẫn chạy)*, `docs/GiaoDienV3_20261211.md`
  - Chỉnh sửa nhỏ `Views/Invoices/*.cshtml`, `Views/Catalog/*.cshtml` nếu phát sinh lỗi hiển thị
- **Commit gợi ý**: `docs(ban-giao): hoan thien anh giao dien, huong dan chay va kiem tra video nghiep vu`

#### Nguyễn Hữu Tài — Kiểm tra phần XML & thuyết trình công nghệ XML
- **Nhiệm vụ**:
  - Kiểm tra phần cài đặt XML, kết quả kiểm tra XML và video **demo công nghệ XML** theo kịch bản.
  - Chạy lại `tools/Verification` và `tools/Check-XmlErrors.ps1` trước khi hợp nhất.
- **Nhánh Git**: `tai/gd4-ban-giao`
- **Source code đẩy lên GitHub**:
  - Cập nhật `docs/HoanThienDoAnXML.md`, `docs/KetQuaKiemTra.md`, `docs/DoiChieuTaiLieu.md`
  - Chỉnh sửa nhỏ `XmlController.cs`, `Views/Xml/*.cshtml` nếu phát sinh lỗi
- **Commit gợi ý**: `docs(ban-giao): hoan thien phan XML, kich ban demo va kiem tra video cong nghe XML`

---

## 4. Quy trình lệnh Git chuẩn cho từng thành viên khi đẩy lên GitHub

Mỗi giai đoạn, từng thành viên thực hiện đúng 5 bước sau:

```powershell
# 1. Cập nhật nhánh main mới nhất trước khi tách nhánh
git checkout main
git pull origin main

# 2. Tạo nhánh cho giai đoạn của mình (ví dụ Hoàng giai đoạn 2)
git checkout -b hoang/gd2-hoadon-giaodien

# 3. Thêm đúng các file thuộc nhiệm vụ của mình (tránh git add . bừa bãi)
git add QLCafeXML/Services/InvoiceService.cs
git add QLCafeXML/Controllers/InvoicesController.cs
# ... (thêm các file còn lại theo danh sách ở mục 3)

# 4. Kiểm tra lại danh sách file sắp commit và build thử
git status
dotnet build QLCafeXML

# 5. Commit và đẩy lên GitHub, sau đó tạo Pull Request vào main
git commit -m "feat(hoa-don): hoa don, ban phuc vu, thanh toan, ban in 80mm va giao dien V3"
git push -u origin hoang/gd2-hoadon-giaodien
```

> **Không bao giờ commit**: `QLCafeXML/appsettings.Local.json` (chuỗi kết nối SQL), `App_Data/Keys/`, `XMLData/Backups/`, `bin/`, `obj/`.

### Thứ tự Merge Pull Request cuối mỗi giai đoạn
1. **Thắng** merge PR vào `main` trước → thông báo nhóm.
2. **Hoàng** chạy `git pull origin main` trên nhánh của mình, giải quyết xung đột (nếu có ở `_Layout.cshtml` / `cafe-theme.css` / `Program.cs`), `dotnet build` xanh → merge PR vào `main`.
3. **Tài** chạy `git pull origin main` trên nhánh của mình, giải quyết xung đột (nếu có ở `CatalogController.cs` / `SqlCafeUpgradeService.cs`), build + chạy `dotnet run --project tools/Verification` xanh → merge PR vào `main`.
4. Sau khi cả 3 merge xong, **Thắng** gắn tag phiên bản (ví dụ `v0.1-gd1`, `v0.2-gd2`, `v0.3-gd3`, `v1.0-final`) để dễ theo dõi tiến độ trên GitHub.
