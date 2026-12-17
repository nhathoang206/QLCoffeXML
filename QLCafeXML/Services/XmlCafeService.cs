using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using QLCafeXML.Models;

namespace QLCafeXML.Services;

public sealed class XmlCafeService(IWebHostEnvironment environment)
{
    private static readonly UTF8Encoding Utf8 = new(false, true);
    private readonly string path = Path.Combine(environment.ContentRootPath, "XMLData", "QLCAFE.xml");
    public string SchemaPath { get; } = Path.Combine(environment.ContentRootPath, "Schemas", "QLCAFE.xsd");
    private readonly XmlSchemaValidator validator = new(Path.Combine(environment.ContentRootPath, "Schemas", "QLCAFE.xsd"));
    private string BackupDirectory => Path.Combine(Path.GetDirectoryName(path)!, "Backups");

    public (string Content, string Version) Read() => ReadFile(path);
    public string Version => Read().Version;

    public (string Content, string Version) ReadWorkspace()
    {
        try { return Read(); }
        catch (FileNotFoundException) { return ("", ""); }
        catch (DirectoryNotFoundException) { return ("", ""); }
    }

    public List<string> Validate(string content) => validator.Validate(content);
    public DataSet Snapshot() => validator.Parse(Read().Content);

    public T WithSnapshot<T>(string version, Func<DataSet, T> action) => Locked(() =>
    {
        var current = Read();
        EnsureVersion(current.Version, version);
        return action(validator.Parse(current.Content));
    });

    public DataTable List(string name, string? search = null, string? status = null, string? category = null,
        string engine = "dom", decimal? minPrice = null, decimal? maxPrice = null, string sort = "code")
        => Filter(ReadCatalog(Read().Content, engine), name, search, status, category, minPrice, maxPrice, sort);

    internal DataSet ReadCatalog(string content, string engine) => validator.Parse(content,
        () => engine == "linq" ? LoadLinq(content).CreateReader() : new XmlNodeReader(LoadDom(content)));

    internal static DataTable Filter(DataSet data, string name, string? search = null, string? status = null,
        string? category = null, decimal? minPrice = null, decimal? maxPrice = null, string sort = "code")
    {
        var entity = CafeSchema.Get(name);
        CafeSchema.ValidatePriceRange(minPrice, maxPrice);
        var table = data.Tables[name]!;
        IEnumerable<DataRow> rows = table.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var compare = CultureInfo.GetCultureInfo("vi-VN").CompareInfo;
            var textFields = entity.Fields.Where(field => field.Type == typeof(string)).ToArray();
            rows = rows.Where(row => textFields.Any(field => compare.IndexOf(row.Field<string>(field.Name) ?? "",
                search.Trim(), CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0));
        }
        if (!string.IsNullOrWhiteSpace(status) && table.Columns.Contains("TrangThai"))
            rows = rows.Where(row => row.Field<string>("TrangThai") == status);
        if (name == "Mon")
        {
            rows = rows.Where(row => (string.IsNullOrWhiteSpace(category) || row.Field<string>("MaLoai") == category)
                && (!minPrice.HasValue || row.Field<decimal>("DonGia") >= minPrice)
                && (!maxPrice.HasValue || row.Field<decimal>("DonGia") <= maxPrice));
        }
        var comparer = StringComparer.Create(CultureInfo.GetCultureInfo("vi-VN"), true);
        rows = name == "Mon" ? sort switch
        {
            "price-up" => rows.OrderBy(row => row.Field<decimal>("DonGia")).ThenBy(row => row.Field<string>("TenMon"), comparer).ThenBy(row => row.Field<string>("MaMon")),
            "price-down" => rows.OrderByDescending(row => row.Field<decimal>("DonGia")).ThenBy(row => row.Field<string>("TenMon"), comparer).ThenBy(row => row.Field<string>("MaMon")),
            "name" => rows.OrderBy(row => row.Field<string>("TenMon"), comparer).ThenBy(row => row.Field<string>("MaMon")),
            _ => rows.OrderBy(row => row.Field<string>(entity.Key))
        } : rows.OrderBy(row => row.Field<string>(entity.Key));
        var filtered = table.Clone();
        foreach (var row in rows)
            filtered.ImportRow(row);
        return filtered;
    }

    public void Save(string name, Dictionary<string, object?> values, string? originalId, string engine, string version)
    {
        var entity = Editable(name);
        var fields = entity.Fields.ToDictionary(field => field.Name,
            field => values.TryGetValue(field.Name, out var value) ? CafeSchema.Text(value) : null);
        var parsed = CafeSchema.Parse(entity, fields);
        if (originalId != null && !string.Equals((string?)parsed[entity.Key], originalId, StringComparison.Ordinal))
            throw new CafeException("Không thể đổi mã của bản ghi.");

        Change(version, current =>
        {
            if (engine == "linq")
            {
                var document = LoadLinq(current);
                var root = document.Root!;
                var node = new XElement(name, entity.Fields.Where(field => parsed[field.Name] != null)
                    .Select(field => new XElement(field.Name, CafeSchema.Text(parsed[field.Name]))));
                if (originalId == null)
                    root.Add(node);
                else
                    FindLinq(root, entity, originalId).ReplaceWith(node);
                return document.ToString();
            }

            var dom = LoadDom(current);
            var parent = dom.DocumentElement!;
            var element = dom.CreateElement(name);
            foreach (var field in entity.Fields.Where(field => parsed[field.Name] != null))
            {
                var child = dom.CreateElement(field.Name);
                child.InnerText = CafeSchema.Text(parsed[field.Name]);
                element.AppendChild(child);
            }
            if (originalId == null)
                parent.AppendChild(element);
            else
                parent.ReplaceChild(element, FindDom(parent, entity, originalId));
            return dom.OuterXml;
        });
    }

    public void Delete(string name, string id, string engine, string version)
    {
        var entity = Editable(name);
        Change(version, current =>
        {
            if (engine == "linq")
            {
                var document = LoadLinq(current);
                FindLinq(document.Root!, entity, id).Remove();
                return document.ToString();
            }

            var dom = LoadDom(current);
            var root = dom.DocumentElement!;
            root.RemoveChild(FindDom(root, entity, id));
            return dom.OuterXml;
        });
    }

    public void SaveContent(string content, string version) => Change(version, _ => content);

    public void Export(DataSet snapshot, string version)
    {
        // Mô hình đích chỉ chứa sáu bảng nghiệp vụ, kể cả khi bên gọi truyền thêm bảng khác.
        var data = CafeSchema.EmptyDataSet();
        foreach (var table in data.Tables.Cast<DataTable>())
            foreach (DataRow row in snapshot.Tables[table.TableName]!.Rows)
                table.Rows.Add(table.Columns.Cast<DataColumn>().Select(column => row[column.ColumnName]).ToArray());

        using var output = new StringWriter(CultureInfo.InvariantCulture);
        data.WriteXml(output, XmlWriteMode.IgnoreSchema);
        SaveContent(output.ToString(), version);
    }

    public List<string> XPath(string expression) => XmlXPathService.Evaluate(Read().Content, expression);

    public XmlReport Report(string? invoice = null, string? status = null, DateTime? from = null, DateTime? to = null)
    {
        var content = Read().Content;
        validator.EnsureValid(content);
        return XmlLinqService.Report(LoadLinq(content).Root!, invoice, status, from, to);
    }

    public string Transform(string type, string? data = null)
    {
        var filename = type switch
        {
            "menu" => "ThucDon.xslt",
            "invoices" => "HoaDon.xslt",
            "employees" => "NhanVien.xslt",
            _ => throw new CafeException("Mẫu báo cáo XSLT không tồn tại.")
        };
        var content = Read().Content;
        validator.EnsureValid(content);
        return XmlXsltService.Transform(content, Path.Combine(environment.ContentRootPath, "XSLT", filename), data);
    }

    public List<XmlBackup> Backups() => Directory.Exists(BackupDirectory)
        ? new DirectoryInfo(BackupDirectory).EnumerateFiles("QLCAFE-*.xml")
            .OrderByDescending(file => file.Name, StringComparer.Ordinal)
            .Take(50).Select(file => new XmlBackup(file.Name, file.LastWriteTime, file.Length)).ToList()
        : [];

    public string ReadBackup(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name != Path.GetFileName(name)
            || !name.StartsWith("QLCAFE-", StringComparison.Ordinal) || !name.EndsWith(".xml", StringComparison.Ordinal)
            || !File.Exists(Path.Combine(BackupDirectory, name)))
            throw new CafeException("Bản sao XML không tồn tại.");
        return ReadFile(Path.Combine(BackupDirectory, name)).Content;
    }

    public void Restore(string name, string version) => Change(version, _ => ReadBackup(name));

    private void Change(string version, Func<string, string> change)
    {
        Locked(() =>
        {
            var current = ReadWorkspace();
            EnsureVersion(current.Version, version);
            var content = change(current.Content);
            // Nội dung trong bộ soạn thảo được ghi và tải xuống bằng UTF-8.
            var documentStart = content.TrimStart('\uFEFF');
            if (documentStart.StartsWith("<?xml ", StringComparison.Ordinal))
            {
                var end = documentStart.IndexOf("?>", StringComparison.Ordinal);
                validator.EnsureValid(documentStart);
                content = documentStart[(end + 2)..].TrimStart('\r', '\n');
            }
            else
                content = documentStart;
            validator.EnsureValid(content);
            var bytes = Utf8.GetBytes(content);
            if (bytes.Length > XmlSchemaValidator.MaxBytes)
                throw new CafeException("Tệp XML tối đa 5 MB.");

            var directory = Path.GetDirectoryName(path)!;
            Directory.CreateDirectory(directory);
            var temp = Path.Combine(directory, $".{Guid.NewGuid():N}.tmp");
            try
            {
                using (var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    output.Write(bytes);
                    output.Flush(flushToDisk: true);
                }
                if (current.Version.Length != 0)
                {
                    Directory.CreateDirectory(BackupDirectory);
                    var name = $"QLCAFE-{DateTime.UtcNow:yyyyMMdd-HHmmss-fffffff}-{Guid.NewGuid():N}.xml";
                    File.Copy(path, Path.Combine(BackupDirectory, name));
                }
                File.Move(temp, path, overwrite: true);
            }
            finally
            {
                File.Delete(temp);
            }
            return true;
        });
    }

    private T Locked<T>(Func<T> action)
    {
        var fullPath = Path.GetFullPath(path);
        if (OperatingSystem.IsWindows())
            fullPath = fullPath.ToUpperInvariant();
        using var mutex = new Mutex(false, "QLCafeXml-" + Convert.ToHexString(SHA256.HashData(Utf8.GetBytes(fullPath))));
        try
        {
            if (!mutex.WaitOne(TimeSpan.FromSeconds(30)))
                throw new CafeException("XML đang được cập nhật. Vui lòng thử lại.");
        }
        catch (AbandonedMutexException) { /* Tiến trình trước đã thoát, mutex đã được nhận. */ }
        try { return action(); }
        finally { mutex.ReleaseMutex(); }
    }

    private static (string Content, string Version) ReadFile(string filename)
    {
        using var stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        if (stream.Length > XmlSchemaValidator.MaxBytes)
            throw new CafeException("Tệp XML tối đa 5 MB.");
        var bytes = new byte[(int)stream.Length];
        stream.ReadExactly(bytes);
        using var reader = new StreamReader(new MemoryStream(bytes), Utf8, detectEncodingFromByteOrderMarks: true);
        try { return (reader.ReadToEnd(), Convert.ToHexString(SHA256.HashData(bytes))); }
        catch (DecoderFallbackException) { throw new CafeException("Tệp XML có mã hóa không hợp lệ."); }
    }

    private static void EnsureVersion(string actual, string? expected)
    {
        if (!string.Equals(actual, expected, StringComparison.Ordinal))
            throw new CafeException("Phiên bản XML đã thay đổi hoặc bị thiếu. Hãy tải lại trước khi lưu.");
    }

    private static Entity Editable(string name)
    {
        var entity = CafeSchema.Get(name);
        if (!entity.Editable)
            throw new CafeException("Vui lòng dùng chức năng quản lý hóa đơn.");
        return entity;
    }

    private static XmlDocument LoadDom(string content)
    {
        using var reader = XmlSchemaValidator.Open(content);
        var doc = new XmlDocument { XmlResolver = null };
        doc.Load(reader);
        return doc;
    }

    internal static XDocument LoadLinq(string content)
    {
        using var reader = XmlSchemaValidator.Open(content);
        return XDocument.Load(reader);
    }

    private static XElement FindLinq(XElement root, Entity entity, string id) =>
        root.Elements(entity.Name).FirstOrDefault(node => (string?)node.Element(entity.Key) == id)
        ?? throw new CafeException("Không tìm thấy bản ghi trong XML.");

    private static XmlElement FindDom(XmlElement root, Entity entity, string id) =>
        root.ChildNodes.OfType<XmlElement>().FirstOrDefault(node => node.Name == entity.Name && node[entity.Key]?.InnerText == id)
        ?? throw new CafeException("Không tìm thấy bản ghi trong XML.");
}
