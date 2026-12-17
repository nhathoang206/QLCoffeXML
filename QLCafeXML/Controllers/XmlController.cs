using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using QLCafeXML.Models;
using QLCafeXML.Services;

namespace QLCafeXML.Controllers;

[Authorize(Roles = "Admin")]
public sealed class XmlController(XmlCafeService xml, SqlCafeService sql, IDataProtectionProvider protection,
    ILogger<XmlController> logger) : Controller
{
    private ITimeLimitedDataProtector PreviewProtector =>
        protection.CreateProtector("QLCafeXML.XmlImportPreview.v1").ToTimeLimitedDataProtector();

    [HttpGet]
    public IActionResult Index() => View(Workspace());

    [HttpGet]
    public IActionResult Download() =>
        File(Encoding.UTF8.GetBytes(xml.Read().Content), "application/xml; charset=utf-8", "QLCAFE.xml");

    [HttpGet]
    public IActionResult Schema() => PhysicalFile(xml.SchemaPath, "application/xml", "QLCAFE.xsd");

    [HttpGet]
    public IActionResult DownloadBackup(string name) =>
        File(Encoding.UTF8.GetBytes(xml.ReadBackup(name)), "application/xml; charset=utf-8", name);

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Validate(string? content, string? version)
        => View("Index", Workspace(content ?? "", version ?? ""));

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult XPath(string? expression)
    {
        var model = Workspace();
        model.XPath = expression ?? "";
        try { model.Results = xml.XPath(model.XPath); }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Không thực hiện được truy vấn XPath");
            model.Messages.Add(UiErrors.Message(ex));
        }
        return View("Index", model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Save(string? content, string? version) =>
        Update(() => xml.SaveContent(content ?? "", version ?? ""), "Đã kiểm tra và lưu XML.");

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(5_500_000), RequestFormLimits(MultipartBodyLengthLimit = 5_500_000)]
    public IActionResult Upload(IFormFile? file, string? version) => Update(() =>
    {
        if (file == null || file.Length == 0 || !string.Equals(Path.GetExtension(file.FileName), ".xml", StringComparison.OrdinalIgnoreCase))
            throw new CafeException("Chọn tệp .xml để tải lên.");
        if (file.Length > XmlSchemaValidator.MaxBytes)
            throw new CafeException("Tệp XML tối đa 5 MB.");
        using var reader = new StreamReader(file.OpenReadStream(), new UTF8Encoding(false, true), detectEncodingFromByteOrderMarks: true);
        try { xml.SaveContent(reader.ReadToEnd(), version ?? ""); }
        catch (DecoderFallbackException) { throw new CafeException("Tệp XML có mã hóa không hợp lệ."); }
    }, "Đã tải lên, kiểm tra và lưu XML.");

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Restore(string name, string? version) =>
        Update(() => xml.Restore(name, version ?? ""), "Đã phục hồi bản sao XML.");

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Export(string? version) =>
        Update(() => xml.Export(sql.Snapshot(), version ?? ""), "Đã xuất sáu bảng nghiệp vụ từ SQL Server sang XML.");

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult PreviewImport(string? version, bool replace)
    {
        try
        {
            if (string.IsNullOrEmpty(version) || !ModelState.IsValid)
                throw new CafeException("Hãy tải lại XML và chọn chế độ đồng bộ.");
            var preview = xml.WithSnapshot(version, data => sql.PreviewImport(data, version, replace));
            var state = new ImportConfirmation(preview.XmlVersion, preview.SqlVersion, preview.Replace, User.Identity!.Name!);
            ViewBag.Confirmation = PreviewProtector.Protect(JsonSerializer.Serialize(state), TimeSpan.FromMinutes(15));
            return View(preview);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Không xem trước được đồng bộ XML");
            TempData["Error"] = UiErrors.Message(ex);
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Import(string? confirmation, bool confirmed) => Update(() =>
    {
        if (!confirmed || string.IsNullOrEmpty(confirmation))
            throw new CafeException("Hãy xem trước thay đổi và xác nhận trước khi nhập XML.");
        ImportConfirmation? state;
        try { state = JsonSerializer.Deserialize<ImportConfirmation>(PreviewProtector.Unprotect(confirmation)); }
        catch (CryptographicException) { throw new CafeException("Hãy xem trước thay đổi lại. Xác nhận đã hết hạn hoặc không hợp lệ."); }

        if (state == null || state.User != User.Identity!.Name)
            throw new CafeException("Hãy xem trước thay đổi bằng tài khoản hiện tại.");
        xml.WithSnapshot(state.XmlVersion, data =>
        {
            sql.Import(data, state.Replace, state.SqlVersion, state.User);
            return true;
        });
        TempData["Success"] = state.Replace ? "Đã đồng bộ toàn bộ từ XML sang SQL Server." : "Đã gộp XML vào SQL Server.";
    });

    [HttpGet]
    public IActionResult Html(string type = "menu", string? data = null) =>
        Content(xml.Transform(type, data), "text/html; charset=utf-8");

    [HttpGet]
    public IActionResult Report(string? invoice, string? status, DateTime? from, DateTime? to)
    {
        if (!ModelState.IsValid)
            throw new CafeException("Ngày lọc không hợp lệ.");
        ViewBag.Invoice = invoice;
        ViewBag.Status = status;
        ViewBag.From = from?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        ViewBag.To = to?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        return View(xml.Report(invoice, status, from, to));
    }

    private XmlWorkspaceViewModel Workspace(string? editedContent = null, string? editedVersion = null)
    {
        var (content, version) = xml.ReadWorkspace();
        var model = new XmlWorkspaceViewModel
        {
            Content = editedContent ?? content,
            Version = editedVersion ?? version,
            Backups = xml.Backups()
        };
        if (editedContent == null && version.Length == 0)
        {
            model.Messages.Add("Chưa có tệp XML. Hãy xuất từ SQL Server hoặc tải tệp .xml lên.");
            return model;
        }

        model.Messages = xml.Validate(model.Content);
        model.Valid = model.Messages.Count == 0;
        if (model.Valid)
        {
            var root = XmlCafeService.LoadLinq(model.Content).Root!;
            model.Counts = CafeSchema.Entities.ToDictionary(entity => entity.Name, entity => root.Elements(entity.Name).Count());
            model.CategoryCounts = XmlLinqService.Categories(root);
        }
        return model;
    }

    private IActionResult Update(Action operation, string? success = null)
    {
        try
        {
            operation();
            if (success != null)
                TempData["Success"] = success;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Không cập nhật được XML tại {Action}", RouteData.Values["action"]);
            TempData["Error"] = UiErrors.Message(ex);
        }
        return RedirectToAction(nameof(Index));
    }

    private sealed record ImportConfirmation(string XmlVersion, string SqlVersion, bool Replace, string User);
}
