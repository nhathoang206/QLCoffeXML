using System.Data;
using System.Text;
using System.Xml.Linq;
using Microsoft.Extensions.FileProviders;
using QLCafeXML.Controllers;
using QLCafeXML.Models;
using QLCafeXML.Services;

Console.OutputEncoding = Encoding.UTF8;
var project = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../QLCafeXML"));
var fixture = Directory.CreateTempSubdirectory("QLCafeXmlVerification-");
var dataDirectory = fixture.CreateSubdirectory("XMLData");
var file = Path.Combine(dataDirectory.FullName, "QLCAFE.xml");
var passed = 0;
var failed = 0;
var errorsOnly = args.Contains("--errors");

try
{
    File.Copy(Path.Combine(project, "XMLData", "QLCAFE.xml"), file);
    foreach (var name in new[] { "Schemas", "XSLT" })
    {
        var folder = fixture.CreateSubdirectory(name);
        foreach (var source in Directory.GetFiles(Path.Combine(project, name)))
            File.Copy(source, Path.Combine(folder.FullName, Path.GetFileName(source)));
    }

    var xml = new XmlCafeService(new FixtureEnvironment { ContentRootPath = fixture.FullName });
    var seed = xml.Read();
    var seedData = xml.Snapshot();

    if (!errorsOnly)
    {
        Check("XSD và dữ liệu mẫu sáu bảng nghiệp vụ", () =>
        {
            Require(xml.Validate(seed.Content).Count == 0);
            Require(seedData.Tables.Count == 6 && !seedData.Tables.Contains("TaiKhoan"));
            Require(xml.XPath("count(//Mon)").Single() == "15");
        });
        foreach (var engine in new[] { "dom", "linq" })
        {
            Check($"Thêm, sửa, xóa và đọc lại XML bằng {engine}", () =>
            {
                xml.Save("Mon", Drink(), null, engine, xml.Version);
                Require(File.ReadAllText(file).Contains("MTEST"));
                var reopened = new XmlCafeService(new FixtureEnvironment { ContentRootPath = fixture.FullName });
                Require(reopened.List("Mon", "MTEST", engine: engine).Rows.Count == 1);
                xml.Save("Mon", Drink(25000m), "MTEST", engine, xml.Version);
                Require(reopened.List("Mon", "MTEST", engine: engine).Rows[0].Field<decimal>("DonGia") == 25000m);
                xml.Delete("Mon", "MTEST", engine, xml.Version);
                Require(reopened.List("Mon", "MTEST", engine: engine).Rows.Count == 0);
            });
            Check($"Tìm theo tên, loại và khoảng giá bằng {engine}", () =>
            {
                var rows = xml.List("Mon", "cà phê", "Đang bán", "L001", engine, 20000, 29000, "price-down");
                Require(rows.AsEnumerable().Select(row => row.Field<string>("MaMon")).SequenceEqual(["M002", "M001"]));
            });
        }
        Check("XPath trả nút và kết quả tổng hợp", () =>
        {
            Require(xml.XPath("//Mon[DonGia < 30000]").Count == 4);
            Require(xml.XPath("sum(//HoaDon/TongTien)").Single() == "275000");
            Require(xml.XPath("boolean(//Mon[MaMon='M001'])").Single() == "True");
        });
        Check("LINQ nối năm bảng và tính doanh thu thu tiền", () =>
        {
            var report = xml.Report();
            Require(report.Rows.Count == 8 && report.SoldQuantity == 9 && report.Total == 275000m);
            var invoice = xml.Report("HD001", "Đã thanh toán", new(2026, 10, 1), new(2026, 10, 1));
            Require(invoice.Rows.Count == 3 && invoice.Total == 75000m);
        });
        Check("LINQ sử dụng ngày thu tiền và bỏ hóa đơn chưa thu khỏi doanh thu", () =>
        {
            var changed = XDocument.Parse(seed.Content);
            var headers = changed.Root!.Elements("HoaDon").ToArray();
            headers[0].Add(new XElement("NgayThanhToan", "2026-10-05T10:00:00"));
            headers[1].SetElementValue("TrangThai", "Chưa thanh toán");
            changed.Root.Elements("Ban").Single(row => (string?)row.Element("MaBan") == "B002")
                .SetElementValue("TrangThai", "Có khách");
            xml.SaveContent(changed.ToString(), xml.Version);
            Require(xml.Report().Total == 180000m && xml.Report(status: "Chưa thanh toán").Rows.Count == 2);
            Require(xml.Report("HD001", from: new(2026, 10, 5), to: new(2026, 10, 5)).Total == 75000m);
        });
        Check("XSLT lọc thực đơn, nhân viên và hóa đơn bằng Data", () =>
        {
            var menu = xml.Transform("menu", "L002");
            Require(menu.Contains("M006") && !menu.Contains("M001"));
            var employees = xml.Transform("employees", "NV001");
            Require(employees.Contains("Trần Nhật Hoàng") && !employees.Contains("NV002"));
            var invoices = xml.Transform("invoices", "HD001");
            Require(invoices.Contains("HD001") && !invoices.Contains("HD002"));
        });
        Check("Xuất DataSet, đọc lại đúng nghiệp vụ và bỏ bảng tài khoản", () =>
        {
            var data = seedData.Copy();
            data.Tables.Add("TaiKhoan");
            xml.Export(data, xml.Version);
            Require(xml.Snapshot().GetXml() == seedData.GetXml() && !xml.Read().Content.Contains("TaiKhoan"));
        });
        Check("Sao lưu và phục hồi tạo snapshot mới đúng nội dung", () =>
        {
            xml.Save("Mon", Drink(), null, "linq", xml.Version);
            var backup = xml.Backups().First();
            Require(!xml.ReadBackup(backup.Name).Contains("MTEST"));
            xml.Restore(backup.Name, xml.Version);
            Require(seed.Content == xml.Read().Content && xml.Backups().Any(item => item.Name != backup.Name));
        });
    }

    Check("XML sai cú pháp có dòng lỗi, không ghi đè", () =>
    {
        var before = xml.Read();
        Require(xml.Validate("<NewDataSet>").Single().Contains("dòng"));
        Reject(() => xml.SaveContent("<NewDataSet>", xml.Version));
        Require(xml.Read() == before);
    });
    Check("XSD từ chối giá âm, trạng thái lạ, khóa trùng và khóa ngoại sai", () =>
    {
        CheckSchemaError("<DonGia>20000</DonGia>", "<DonGia>-1</DonGia>");
        CheckSchemaError("<TrangThai>Đang bán</TrangThai>", "<TrangThai>Không rõ</TrangThai>");
        CheckSchemaError("<MaMon>M002</MaMon>", "<MaMon>M001</MaMon>");
        CheckSchemaError("<MaLoai>L001</MaLoai>", "<MaLoai>L999</MaLoai>");
        Require(xml.Validate("<NewDataSet xmlns='urn:wrong'/>").Count > 0);
        Require(xml.Validate("<NewDataSet><TaiKhoan/></NewDataSet>").Count > 0);
    });
    Check("Từ chối tổng tiền sai nghiệp vụ dù đúng kiểu XSD", () =>
    {
        var invalid = seed.Content.Replace("<TongTien>75000</TongTien>", "<TongTien>1</TongTien>");
        Require(xml.Validate(invalid).Any(error => error.Contains("tổng tiền")));
        Reject(() => xml.SaveContent(invalid, xml.Version));
    });
    Check("XML có DTD và XPath sai bị từ chối", () =>
    {
        Require(xml.Validate("<!DOCTYPE NewDataSet><NewDataSet/>").Single().Contains("DTD"));
        try { _ = xml.XPath("//Mon["); }
        catch (System.Xml.XPath.XPathException) { return; }
        throw new InvalidOperationException("XPath sai được chấp nhận.");
    });
    Check("Thiếu phiên bản hoặc phiên bản cũ bị từ chối khi sửa và phục hồi", () =>
    {
        var before = xml.Read();
        Reject(() => xml.Save("Mon", Drink(), null, "dom", ""));
        xml.Save("Mon", Drink(), null, "linq", before.Version);
        var saved = xml.Read();
        Reject(() => xml.SaveContent(before.Content, before.Version));
        Reject(() => xml.Restore(xml.Backups().First().Name, before.Version));
        Require(xml.Read() == saved);
    });
    Check("Hai người ghi cùng phiên bản chỉ có một thao tác thành công", () =>
    {
        var version = xml.Version;
        var succeeded = 0;
        Parallel.For(0, 2, index =>
        {
            try
            {
                var values = Drink();
                values["MaMon"] = "C" + index;
                xml.Save("Mon", values, null, "linq", version);
                Interlocked.Increment(ref succeeded);
            }
            catch (CafeException ex) when (ex.Message.Contains("Phiên bản XML")) { }
        });
        Require(succeeded == 1 && xml.Snapshot().Tables["Mon"]!.Rows.Count == 16);
    });
    Check("Không thể xóa loại hoặc món đang được tham chiếu", () =>
    {
        Reject(() => xml.Delete("LoaiMon", "L001", "dom", xml.Version));
        Reject(() => xml.Delete("Mon", "M001", "linq", xml.Version));
        Require(xml.Read() == seed);
    });
    Check("Từ chối đường dẫn bản sao ngoài thư mục", () =>
        Reject(() => xml.Restore("../QLCAFE.xml", xml.Version)));
    Check("Nguồn XML độc lập khi SQL không thể kết nối", () =>
    {
        var sql = new SqlCafeService(new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?> { ["ConnectionStrings:QLCAFE"] = "Data Source=localhost,1;Connect Timeout=1;Integrated Security=True;Encrypt=False" }).Build());
        try { using var connection = sql.Connect(); throw new InvalidOperationException("Kết nối thử phải thất bại."); }
        catch (Microsoft.Data.SqlClient.SqlException) { }
        var controller = new CatalogController(sql, xml, Microsoft.Extensions.Logging.Abstractions.NullLogger<CatalogController>.Instance)
        {
            ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(
                        [new(System.Security.Claims.ClaimTypes.Role, "Admin")], "Verification"))
                }
            }
        };
        foreach (var engine in new[] { "dom", "linq" })
        {
            var view = (Microsoft.AspNetCore.Mvc.ViewResult)controller.Index(source: "xml", engine: engine);
            Require(((CatalogViewModel)view.Model!).TotalCount == 15);
            File.WriteAllText(file, "<NewDataSet>");
            Reject(() => controller.Index(source: "xml", engine: engine));
            File.WriteAllText(file, seed.Content);
        }
    });

    void Check(string label, Action action)
    {
        File.WriteAllText(file, seed.Content, new UTF8Encoding(false));
        try { action(); passed++; Console.WriteLine($"PASS {label}"); }
        catch (Exception ex) { failed++; Console.WriteLine($"FAIL {label} · {ex.Message}"); }
    }

    void CheckSchemaError(string before, string after)
    {
        var start = seed.Content.LastIndexOf(before, StringComparison.Ordinal);
        Require(start >= 0);
        var invalid = seed.Content[..start] + after + seed.Content[(start + before.Length)..];
        if (!xml.Validate(invalid).Any(error => error.Contains("Lỗi XSD, dòng")))
            throw new InvalidOperationException($"XSD không báo lỗi cho {after}.");
    }
}
finally
{
    fixture.Delete(recursive: true);
}

Console.WriteLine($"RESULT {passed} passed, {failed} failed");
return failed == 0 ? 0 : 1;

static void Require(bool condition)
{
    if (!condition)
        throw new InvalidOperationException("Điều kiện kiểm thử không đạt.");
}

static void Reject(Action action)
{
    try { action(); }
    catch (CafeException) { return; }
    throw new InvalidOperationException("Dữ liệu sai được chấp nhận.");
}

static Dictionary<string, object?> Drink(decimal price = 24000m) => new()
{
    ["MaMon"] = "MTEST", ["TenMon"] = "Món kiểm thử", ["MaLoai"] = "L001",
    ["DonGia"] = price, ["TrangThai"] = "Đang bán"
};

sealed class FixtureEnvironment : IWebHostEnvironment
{
    public string ApplicationName { get; set; } = "QLCafeXML.Verification";
    public string EnvironmentName { get; set; } = "Development";
    public string WebRootPath { get; set; } = "";
    public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    public required string ContentRootPath { get; set; }
    public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
}
