# Đối chiếu phần XML với nội dung môn học

Phạm vi đối chiếu dựa trên bảng phân công của nhóm và mục **Cấu trúc cài đặt theo tài liệu giảng viên** trên trang Hướng dẫn trong kho mã. Các tệp giáo trình gốc được nhắc trong bảng phân công cần được đối chiếu riêng khi có bản tài liệu.

| Nội dung | Vị trí mã nguồn | Dấu hiệu kiểm tra |
| --- | --- | --- |
| Bài 1–3, XML DOM | [XmlCafeService](../QLCafeXML/Services/XmlCafeService.cs) | `CreateElement`, `AppendChild`, `ReplaceChild`, `RemoveChild` cập nhật tệp qua tab XmlDocument. |
| Bài 4a, SQL → XML | [SqlCafeUpgradeService](../QLCafeXML/Services/SqlCafeUpgradeService.cs), [XmlCafeService](../QLCafeXML/Services/XmlCafeService.cs) | `SqlDataAdapter.Fill` đọc snapshot, `DataSet.WriteXml` tạo XML sáu bảng. |
| Bài 4b, XML → SQL | [XmlSchemaValidator](../QLCafeXML/Services/XmlSchemaValidator.cs), [SqlCafeService](../QLCafeXML/Services/SqlCafeService.cs) | `DataSet.ReadXml` đọc dữ liệu có kiểu, bản xem trước liệt kê thay đổi, transaction bảo vệ lúc nhập. |
| Bài 5–6, XDocument và LINQ | [XmlCafeService](../QLCafeXML/Services/XmlCafeService.cs), [XmlLinqService](../QLCafeXML/Services/XmlLinqService.cs) | CRUD với `XElement`, lọc theo loại và khoảng giá, join năm bảng, group và sum. |
| XPath | [XmlXPathService](../QLCafeXML/Services/XmlXPathService.cs) | `XPathNavigator.Evaluate` xử lý kết quả dạng nút, số hoặc boolean. |
| XSD | [QLCAFE.xsd](../QLCafeXML/Schemas/QLCAFE.xsd) | Khóa ghép `MaHD/MaMon` và `xs:keyref` kiểm tra tham chiếu. Lỗi hiển thị dòng và cột. |
| XSLT | [XSLT](../QLCafeXML/XSLT), [XmlXsltService](../QLCafeXML/Services/XmlXsltService.cs) | Ba mẫu HTML dùng `XslCompiledTransform` và tham số `Data`. |
| Tệp mẫu | [Generate-XmlData.ps1](../tools/Generate-XmlData.ps1) | Tái tạo tệp XML từ các khối INSERT nghiệp vụ trong SQL mẫu mà không chạy script SQL. |

Khi chỉnh phần cài đặt trong báo cáo, dùng kết quả thực thi trên nhánh `Huu-Tai` tại [Kết quả kiểm tra XML](KetQuaKiemTra.md).
