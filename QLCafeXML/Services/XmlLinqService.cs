using System.Xml.Linq;
using QLCafeXML.Models;

namespace QLCafeXML.Services;

public static class XmlLinqService
{
    public static XmlReport Report(XElement root, string? invoice = null, string? status = null,
        DateTime? startDate = null, DateTime? endDate = null)
    {
        if (startDate?.Date > endDate?.Date)
            throw new CafeException("Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.");

        var lines =
            from header in root.Elements("HoaDon")
            let id = (string)header.Element("MaHD")!
            let state = (string)header.Element("TrangThai")!
            let created = (DateTime)header.Element("NgayLap")!
            let date = state == "Đã thanh toán" ? (DateTime?)header.Element("NgayThanhToan") ?? created : created
            where (string.IsNullOrWhiteSpace(invoice) || id.Equals(invoice, StringComparison.OrdinalIgnoreCase))
                && (string.IsNullOrWhiteSpace(status) || state == status)
                && (!startDate.HasValue || date.Date >= startDate.Value.Date)
                && (!endDate.HasValue || date.Date <= endDate.Value.Date)
            join line in root.Elements("ChiTietHoaDon") on id equals (string)line.Element("MaHD")!
            join table in root.Elements("Ban") on (string)header.Element("MaBan")! equals (string)table.Element("MaBan")!
            join employee in root.Elements("NhanVien") on (string)header.Element("MaNV")! equals (string)employee.Element("MaNV")!
            join drink in root.Elements("Mon") on (string)line.Element("MaMon")! equals (string)drink.Element("MaMon")!
            orderby created descending, id, (string)drink.Element("MaMon")!
            select new
            {
                DrinkId = (string)drink.Element("MaMon")!,
                Row = new XmlReportRow(id, created, (string)table.Element("TenBan")!, (string)employee.Element("HoTen")!,
                    (string)drink.Element("TenMon")!, (int)line.Element("SoLuong")!, (decimal)line.Element("DonGia")!,
                    (decimal)line.Element("ThanhTien")!, state)
            };

        var matches = lines.ToList();
        var paid = matches.Where(x => x.Row.TrangThai == "Đã thanh toán").ToList();
        var best = paid.GroupBy(x => (x.DrinkId, x.Row.TenMon))
            .Select(group => new BestSeller(group.Key.DrinkId, group.Key.TenMon,
                group.Sum(x => (long)x.Row.SoLuong), group.Sum(x => x.Row.ThanhTien)))
            .OrderByDescending(x => x.SoLuong).ThenByDescending(x => x.DoanhThu).ThenBy(x => x.MaMon)
            .ToList();
        return new(matches.Select(x => x.Row).ToList(), best, paid.Sum(x => x.Row.ThanhTien));
    }

    public static List<XmlCategoryCount> Categories(XElement root) =>
        (from category in root.Elements("LoaiMon")
         let id = (string)category.Element("MaLoai")!
         join drink in root.Elements("Mon") on id equals (string)drink.Element("MaLoai")! into drinks
         orderby id
         select new XmlCategoryCount(id, (string)category.Element("TenLoai")!, drinks.Count())).ToList();
}
