using System.Data;
using System.Xml;
using System.Xml.Schema;
using QLCafeXML.Models;

namespace QLCafeXML.Services;

public sealed class XmlSchemaValidator(string schemaPath)
{
    public const int MaxBytes = 5_000_000;
    private readonly Lazy<XmlSchemaSet> schema = new(() =>
    {
        var schemas = new XmlSchemaSet { XmlResolver = null };
        using var reader = XmlReader.Create(schemaPath, ReaderSettings());
        schemas.Add(null, reader);
        schemas.Compile();
        return schemas;
    });

    internal static XmlReaderSettings ReaderSettings() => new()
    {
        DtdProcessing = DtdProcessing.Prohibit,
        XmlResolver = null,
        MaxCharactersInDocument = MaxBytes
    };

    internal static XmlReader Open(string content) => XmlReader.Create(new StringReader(content), ReaderSettings());

    public List<string> Validate(string content) => ReadData(content, null, out _);

    public void EnsureValid(string content) => Parse(content);

    public DataSet Parse(string content, Func<XmlReader>? readWith = null)
    {
        var errors = ReadData(content, readWith, out var data);
        if (errors.Count != 0)
            throw new CafeException(string.Join(Environment.NewLine, errors));
        return data!;
    }

    private List<string> ReadData(string content, Func<XmlReader>? readWith, out DataSet? data)
    {
        data = null;
        var errors = new List<string>();
        try
        {
            if (System.Text.Encoding.UTF8.GetByteCount(content) > MaxBytes)
                return ["Tệp XML tối đa 5 MB."];
            var settings = ReaderSettings();
            settings.Schemas = schema.Value;
            settings.ValidationType = ValidationType.Schema;
            settings.ValidationEventHandler += (_, args) =>
            {
                if (errors.Count < 20 && args.Severity == XmlSeverityType.Error)
                    errors.Add($"Lỗi XSD, dòng {args.Exception.LineNumber}, cột {args.Exception.LinePosition}: {args.Message}");
            };
            using (var reader = XmlReader.Create(new StringReader(content), settings))
                while (reader.Read()) { }

            if (errors.Count != 0)
                return errors;

            // Khi tài liệu có namespace lạ, XmlReader có thể bỏ qua xác thực vì không có schema tương ứng.
            using var typedReader = readWith?.Invoke() ?? Open(content);
            typedReader.MoveToContent();
            if (typedReader.LocalName != "NewDataSet" || typedReader.NamespaceURI.Length != 0)
                return ["Lỗi XSD: phần tử gốc phải là NewDataSet và không có namespace."];

            var snapshot = CafeSchema.EmptyDataSet();
            snapshot.ReadXml(typedReader, XmlReadMode.IgnoreSchema);
            CafeIntegrity.Ensure(snapshot);
            data = snapshot;
        }
        catch (XmlException ex)
        {
            errors.Add($"XML sai cú pháp hoặc chứa DTD không được phép (dòng {ex.LineNumber}, cột {ex.LinePosition}).");
        }
        catch (CafeException ex)
        {
            errors.Add(ex.Message);
        }
        catch (DataException)
        {
            errors.Add("Dữ liệu XML vi phạm kiểu dữ liệu, khóa hoặc ràng buộc bảng.");
        }
        catch (FormatException)
        {
            errors.Add("Dữ liệu XML có giá trị không đọc được theo kiểu của bảng.");
        }
        return errors;
    }
}
