using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using QLCafeXML.Models;

namespace QLCafeXML.Services;

public static class XmlXPathService
{
    public static List<string> Evaluate(string content, string expression)
    {
        if (string.IsNullOrWhiteSpace(expression) || expression.Length > 1000)
            throw new CafeException("Nhập biểu thức XPath có độ dài từ 1 đến 1.000 ký tự.");

        using var reader = XmlSchemaValidator.Open(content);
        var navigator = new XPathDocument(reader).CreateNavigator();
        var result = navigator.Evaluate(expression);
        if (result is not XPathNodeIterator nodes)
            return [Convert.ToString(result, CultureInfo.InvariantCulture) ?? ""];

        var results = new List<string>();
        while (results.Count < 100 && nodes.MoveNext())
        {
            var node = nodes.Current!;
            var value = node.NodeType is XPathNodeType.Element or XPathNodeType.Root ? node.OuterXml : node.Value;
            results.Add(value.Length > 4000 ? value[..4000] + "…" : value);
        }
        if (nodes.MoveNext())
            results.Add("Chỉ hiển thị 100 kết quả đầu tiên.");
        return results;
    }
}
