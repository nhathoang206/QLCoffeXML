using System.Globalization;
using System.Xml;
using System.Xml.Xsl;

namespace QLCafeXML.Services;

public static class XmlXsltService
{
    public static string Transform(string content, string stylesheet, string? data = null)
    {
        var transform = new XslCompiledTransform();
        using (var reader = XmlReader.Create(stylesheet, XmlSchemaValidator.ReaderSettings()))
            transform.Load(reader, XsltSettings.Default, stylesheetResolver: null);

        var arguments = new XsltArgumentList();
        arguments.AddParam("Data", "", data ?? "");
        using var input = XmlSchemaValidator.Open(content);
        using var output = new Utf8StringWriter();
        using (var writer = XmlWriter.Create(output, transform.OutputSettings))
            transform.Transform(input, arguments, writer, documentResolver: null);
        return output.ToString();
    }

    private sealed class Utf8StringWriter() : StringWriter(CultureInfo.InvariantCulture)
    {
        public override System.Text.Encoding Encoding => System.Text.Encoding.UTF8;
    }
}
